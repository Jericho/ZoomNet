// Install tools.
#tool dotnet:?package=GitVersion.Tool&version=7.0.2


///////////////////////////////////////////////////////////////////////////////
// ARGUMENTS
///////////////////////////////////////////////////////////////////////////////

var output = Argument<string>("output", "json");
var targetPath = Argument<string>("targetPath", "D:\\_build\\ZoomNet");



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
});

Teardown(context =>
{
	Information("Finished running tasks.");
});


///////////////////////////////////////////////////////////////////////////////
// TASK DEFINITIONS
///////////////////////////////////////////////////////////////////////////////

Task("GitVersion")
	.Does(() =>
{
	var gitVersionExe = Context.Tools.Resolve(Context.IsRunningOnWindows() ? "dotnet-gitversion.cmd" : "dotnet-gitversion");
	var args = $"--output {output} --log-file \"gitversion.log\" --verbosity Diagnostic --target-path \"{targetPath}\"";

	using (var myProcess = new System.Diagnostics.Process())
	{
		var myProcessStartInfo = new System.Diagnostics.ProcessStartInfo(gitVersionExe.FullPath, args);

		myProcessStartInfo.UseShellExecute = false;
		myProcessStartInfo.RedirectStandardOutput = true;
		myProcessStartInfo.RedirectStandardError = true;
		myProcess.StartInfo = myProcessStartInfo;
		myProcess.Start();

		myProcess.WaitForExit();

		var processResult = myProcess.ExitCode;
		if (processResult != 0)
		{
			Information($"{gitVersionExe} did not complete successfully. Result code: {processResult}");
		}

		var logs = myProcess
			.StandardOutput
			.ReadToEnd()
			.Split(new[] { Environment.NewLine }, StringSplitOptions.None)
			.Where(l => !string.IsNullOrWhiteSpace(l))
			.ToArray();
			if (logs.Length > 0)
		{
			var logMsg = string.Join(Environment.NewLine, logs);
			Information($"{gitVersionExe} wrote the following message to the STANDARD output:");
			Information(logMsg);
		}

		var errors = myProcess
			.StandardError
			.ReadToEnd()
			.Split(new[] { Environment.NewLine }, StringSplitOptions.None)
			.Where(l => !string.IsNullOrWhiteSpace(l))
			.ToArray();
		if (errors.Length > 0)
		{
			var errorMsg = string.Join(Environment.NewLine, errors);
			Information($"{gitVersionExe} wrote the following message to the ERROR output:");
			Information(errorMsg);
		}
	}
});


///////////////////////////////////////////////////////////////////////////////
// EXECUTION
///////////////////////////////////////////////////////////////////////////////

RunTarget("GitVersion");
