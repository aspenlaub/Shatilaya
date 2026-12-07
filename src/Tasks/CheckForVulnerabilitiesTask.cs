using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Aspenlaub.Net.GitHub.CSharp.Gitty.Interfaces;
using Aspenlaub.Net.GitHub.CSharp.Krus.Interfaces;
using Aspenlaub.Net.GitHub.CSharp.Skladasu.Entities;
using Aspenlaub.Net.GitHub.CSharp.Skladasu.Extensions;
using Autofac;
using Cake.Core.Diagnostics;
using Cake.Frosting;

namespace Aspenlaub.Net.GitHub.CSharp.Shatilaya.Tasks;

[TaskName("CheckForVulnerabilities")]
[TaskDescription("Checking nuget package vulnerabilities")]
[IsDependentOn(typeof(InitializeContextTask))]
public class CheckForVulnerabilitiesTask : AsyncFrostingTask<ShatilayaContext> {
    private const string _dotNetExecutableFileName = "dotnet";

    public override async Task RunAsync(ShatilayaContext context) {
        context.Container.Resolve<IBugChaser>().MakeChaseLogEntry("Executing " + nameof(CheckForVulnerabilitiesTask));
        context.Log.Information($"Checking {context.SolutionFolderWithinOrOutsideSrc} for vulnerabilities");
        IModernProcessRunner runner = context.Container.Resolve<IModernProcessRunner>();
        var errorsAndInfos = new ErrorsAndInfos();
        string arguments = $"list \"{context.SolutionFileFullNameWithinOrOutsideSrc}\" package --vulnerable --include-transitive";
        context.Container.Resolve<IBugChaser>().MakeChaseLogEntry("Executing " + _dotNetExecutableFileName);
        context.Container.Resolve<IBugChaser>().MakeChaseLogEntry("with argument/-s " + arguments);
        context.Container.Resolve<IBugChaser>().MakeChaseLogEntry("in working folder " + context.SolutionFolderWithinOrOutsideSrc.FullName);
        try {
            await runner.RunProcessAsync(_dotNetExecutableFileName, arguments, context.SolutionFolderWithinOrOutsideSrc, errorsAndInfos, CancellationToken.None);
            context.Container.Resolve<IBugChaser>().MakeChaseLogEntry("Past " + _dotNetExecutableFileName);
        } catch (Exception ex) {
            context.Container.Resolve<IBugChaser>().MakeChaseLogEntry(ex.Message);
            throw;
        }
        if (errorsAndInfos.Errors.Any()) {
            throw new Exception(errorsAndInfos.ErrorsToString());
        }

        foreach (string info in errorsAndInfos.Infos) {
            context.Container.Resolve<IBugChaser>().MakeChaseLogEntry(info);
        }

        var givenProjectInfos = errorsAndInfos.Infos.Where(i => i.Contains("given project", StringComparison.InvariantCultureIgnoreCase)).ToList();
        if (givenProjectInfos.Count == 0) {
            throw new Exception("Expected information messages regarding the 'given project'");
        }
        foreach (string info in givenProjectInfos) {
            if (!info.Contains("has no vulnerable", StringComparison.InvariantCultureIgnoreCase)) {
                throw new Exception($"Expected to find 'has no vulnerable' in message {info}");
            }
            context.Log.Information(info);
        }
        context.Container.Resolve<IBugChaser>().MakeChaseLogEntry("Executed " + nameof(CheckForVulnerabilitiesTask));
    }
}