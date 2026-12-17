// Install tools.
#tool dotnet:?package=GitVersion.Tool&version=7.0.2


///////////////////////////////////////////////////////////////////////////////
// ARGUMENTS
///////////////////////////////////////////////////////////////////////////////

var target = Argument<string>("target", "Default");
var configuration = Argument<string>("configuration", "Release");


///////////////////////////////////////////////////////////////////////////////
// GLOBAL VARIABLES
///////////////////////////////////////////////////////////////////////////////

var versionInfo = (GitVersion)null; // Will be calculated in SETUP
var cakeVersion = typeof(ICakeContext).Assembly.GetName().Version.ToString();


///////////////////////////////////////////////////////////////////////////////
// SETUP / TEARDOWN
///////////////////////////////////////////////////////////////////////////////

Setup(context =>
{
	if (context.Log.Verbosity != Verbosity.Diagnostic)
	{
		Information("Increasing verbosity to diagnostic.");
		context.Log.Verbosity = Verbosity.Diagnostic;
	}

	Information("Calculating version info...");
    versionInfo = GitVersion(new GitVersionSettings() { OutputType = GitVersionOutput.Json, MinToolVersion = 7, LogFilePath = "./gitversion.Setup.log" });

	Information("Building version {0} ({1}, {2}) using version {3} of Cake",
		versionInfo.FullSemVer,
		configuration,
		target,
		cakeVersion
	);
});

Teardown(context =>
{
	Information("Finished running tasks.");
});


///////////////////////////////////////////////////////////////////////////////
// TASK DEFINITIONS
///////////////////////////////////////////////////////////////////////////////

Task("AppVeyor-Build_Number")
	.Does(() =>
{
	GitVersion(new GitVersionSettings()
	{
		UpdateAssemblyInfo = false,
		OutputType = GitVersionOutput.BuildServer,
		MinToolVersion = 7,
		LogFilePath = "./gitversion.AppVeyor-Build_Number.log",
	});
});

Task("Upload-AppVeyor-Artifacts")
	.WithCriteria(() => AppVeyor.IsRunningOnAppVeyor)
	.Does(() =>
{
	var allLogFiles = GetFiles($"./*.log");

	foreach (var logFile in allLogFiles)
	{
		AppVeyor.UploadArtifact(logFile.FullPath);
	}
});

///////////////////////////////////////////////////////////////////////////////
// TARGETS
///////////////////////////////////////////////////////////////////////////////

Task("AppVeyor")
	.IsDependentOn("AppVeyor-Build_Number")
	.IsDependentOn("Upload-AppVeyor-Artifacts");


///////////////////////////////////////////////////////////////////////////////
// EXECUTION
///////////////////////////////////////////////////////////////////////////////

RunTarget(target);
