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

	if (target != "Upload-AppVeyor-Artifacts")
	{
		Information("Calculating version info...");
		versionInfo = GitVersion(new GitVersionSettings() { OutputType = GitVersionOutput.Json, MinToolVersion = 7, LogFilePath = "./gitversion.Setup.log" });

		Information("Building version {0} ({1}, {2}) using version {3} of Cake",
			versionInfo.FullSemVer,
			configuration,
			target,
			cakeVersion
		);
	}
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
	try
	{
		var gitVersionExe = Context.Tools.Resolve(Context.IsRunningOnWindows() ? "gitversion.exe" : "gitversion");
		Context.ExecuteCommand(gitVersionExe, $"--output buildserver --log-file \"gitversion.AppVeyor-Build_Number.log\" --verbosity Diagnostic");
	}
	catch (Exception ex)
	{
		Information("Failed to execute GITVERSION.");
		Information("Exception: {0}", ex.Message);
		if (ex.InnerException != null)
		{
			Information("Inner Exception: {0}", ex.InnerException.Message);
		}
	}

/*
	GitVersion(new GitVersionSettings()
	{
		UpdateAssemblyInfo = false,
		OutputType = GitVersionOutput.BuildServer,
		MinToolVersion = 7,
		LogFilePath = "./gitversion.AppVeyor-Build_Number.log",
	});
	*/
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
	.IsDependentOn("AppVeyor-Build_Number");


///////////////////////////////////////////////////////////////////////////////
// EXECUTION
///////////////////////////////////////////////////////////////////////////////

RunTarget(target);

///////////////////////////////////////////////////////////////////////////////
// PRIVATE METHODS
///////////////////////////////////////////////////////////////////////////////
static IDisposable GetDisposableVerbosity(this ICakeContext context, Verbosity verbosity)
{
	return verbosity switch
	{
		Verbosity.Diagnostic => context.DiagnosticVerbosity(),
		Verbosity.Minimal => context.MinimalVerbosity(),
		Verbosity.Normal => context.NormalVerbosity(),
		Verbosity.Quiet => context.QuietVerbosity(),
		Verbosity.Verbose => context.VerboseVerbosity(),
		_ => throw new ArgumentOutOfRangeException(nameof(verbosity), $"Unknown verbosity: {verbosity}"),
	}; 
}

static List<string> ExecuteCommand(this ICakeContext context, FilePath exe, string args, bool captureStandardOutput = false, Verbosity verbosity = Verbosity.Diagnostic)
{
	return context.ExecuteCommand(exe, new ProcessArgumentBuilder().Append(args), captureStandardOutput, verbosity);
}

static List<string> ExecuteCommand(this ICakeContext context, FilePath exe, ProcessArgumentBuilder argsBuilder, bool captureStandardOutput = false, Verbosity verbosity = Verbosity.Diagnostic)
{
	using (context.GetDisposableVerbosity(verbosity))
	{
		var processResult = context.StartProcess(
			exe,
			new ProcessSettings()
			{
				Arguments = argsBuilder,
				RedirectStandardOutput = captureStandardOutput,
				RedirectStandardError= true
			},
			out var redirectedOutput,
			out var redirectedError
		);
		
		if (processResult != 0 || redirectedError.Count() > 0)
		{
			var errorMsg = string.Join(Environment.NewLine, redirectedError.Where(s => !string.IsNullOrWhiteSpace(s)));
			var innerException = !string.IsNullOrEmpty(errorMsg) ? new Exception(errorMsg) : null;
			throw new Exception($"{exe} did not complete successfully. Result code: {processResult}", innerException);
		}
		
		return (redirectedOutput ?? Array.Empty<string>()).ToList();
	}
}