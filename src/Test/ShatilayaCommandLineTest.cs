using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Aspenlaub.Net.GitHub.CSharp.Gitty.Interfaces;
using Aspenlaub.Net.GitHub.CSharp.Krus.Interfaces;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Entities;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Extensions;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Interfaces;
using Aspenlaub.Net.GitHub.CSharp.Seoa.Extensions;
using Aspenlaub.Net.GitHub.CSharp.Skladasu.Entities;
using Aspenlaub.Net.GitHub.CSharp.Skladasu.Interfaces;
using Autofac;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Aspenlaub.Net.GitHub.CSharp.Shatilaya.Test;

[TestClass]
public class ShatilayaCommandLineTest : ShatilayaTestBase {
    [TestMethod]
    public async Task CanCleanRestorePull() {
        Container.Resolve<IBugChaser>().MakeChaseLogEntry(nameof(CanCleanRestorePull));
        PutTogetherRunnerArguments("CleanRestorePull", nameof(CanCleanRestorePull),
            out string executableFullName, out string arguments, out Folder workingFolder);
        IModernProcessRunner processRunner = Container.Resolve<IModernProcessRunner>();
        var errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        Assert.That.ThereWereNoErrors(errorsAndInfos);
        List<string> expectedInfos = [
          "Cleaning", "Restoring", "Pulling"
        ];
        foreach (string expectedInfo in expectedInfos) {
#pragma warning disable MSTEST0037
            Assert.IsTrue(errorsAndInfos.Infos.Any(x => x.Contains(expectedInfo)), $"No info starts with {expectedInfo}");
#pragma warning restore MSTEST0037
        }
    }

    [TestMethod]
    public async Task CanDoLittleThings() {
        Container.Resolve<IBugChaser>().MakeChaseLogEntry(nameof(CanDoLittleThings));
        PutTogetherRunnerArguments("LittleThings", nameof(CanDoLittleThings),
            out string executableFullName, out string arguments, out Folder workingFolder);
        IModernProcessRunner processRunner = Container.Resolve<IModernProcessRunner>();
        var errorsAndInfos = new ErrorsAndInfos();
        Container.Resolve<IBugChaser>().MakeChaseLogEntry("Executing " + executableFullName);
        Container.Resolve<IBugChaser>().MakeChaseLogEntry("with argument/-s " + arguments);
        Container.Resolve<IBugChaser>().MakeChaseLogEntry("in working folder " + workingFolder.FullName);
        try {
            await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        } catch (Exception ex) {
            Container.Resolve<IBugChaser>().MakeChaseLogEntry(ex.Message);
            throw;
        }

        Container.Resolve<IBugChaser>().MakeChaseLogEntry("Executed " + executableFullName);
        Assert.That.ThereWereNoErrors(errorsAndInfos);
        List<string> expectedInfos = [
            "Verifying that the master branch", "Verifying that there are no uncommitted"
        ];
        foreach (string expectedInfo in expectedInfos) {
#pragma warning disable MSTEST0037
            Assert.IsTrue(errorsAndInfos.Infos.Any(x => x.Contains(expectedInfo)), $"No info starts with {expectedInfo}");
#pragma warning restore MSTEST0037
        }
    }

    [TestMethod]
    public async Task CanBuildTestAndCopy() {
        Container.Resolve<IBugChaser>().MakeChaseLogEntry(nameof(CanBuildTestAndCopy));
        PutTogetherRunnerArguments("LittleThings", nameof(CanBuildTestAndCopy),
            out string executableFullName, out string arguments, out Folder workingFolder);
        IModernProcessRunner processRunner = Container.Resolve<IModernProcessRunner>();
        var errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        Assert.That.ThereWereNoErrors(errorsAndInfos);

        PutTogetherRunnerArguments("BuildAndTestDebugAndRelease", nameof(CanBuildTestAndCopy),
            out executableFullName, out arguments, out workingFolder);
        errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        Assert.That.ThereWereNoErrors(errorsAndInfos);

        List<string> expectedInfos = [
            "Building solution in Debug",
            "Running unit and integration tests on Debug artifacts",
            "Running tests in",
            "Passed: 3",
            "Copying Debug artifacts to master Debug binaries folder",
            "Building solution in Release",
            "Running unit and integration tests on Release artifacts",
            "Copying Release artifacts to master Release binaries folder"
        ];
        foreach (string expectedInfo in expectedInfos) {
#pragma warning disable MSTEST0037
            Assert.IsTrue(errorsAndInfos.Infos.Any(x => DeleteExtraBlanks(x).Contains(expectedInfo)), $"No info starts with {expectedInfo}");
#pragma warning restore MSTEST0037
        }
    }

    private static string DeleteExtraBlanks(string s) {
        while (s.Contains("  ")) {
            s = s.Replace("  ", " ");
        }

        return s;
    }

    [TestMethod]
    public async Task CanBuildToTemp() {
        Container.Resolve<IBugChaser>().MakeChaseLogEntry(nameof(CanBuildToTemp));
        PutTogetherRunnerArguments("LittleThings", nameof(CanBuildToTemp),
            out string executableFullName, out string arguments, out Folder workingFolder);
        IModernProcessRunner processRunner = Container.Resolve<IModernProcessRunner>();
        var errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        Assert.That.ThereWereNoErrors(errorsAndInfos);

        PutTogetherRunnerArguments("DebugBuildToTemp", nameof(CanBuildToTemp),
            out executableFullName, out arguments, out workingFolder);
        errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        VerifyOutputToTemporaryFolder("Debug", false, errorsAndInfos);

        PutTogetherRunnerArguments("ReleaseBuildToTemp", nameof(CanBuildToTemp),
            out executableFullName, out arguments, out workingFolder);
        errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        VerifyOutputToTemporaryFolder("Release", false, errorsAndInfos);
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);

        Assert.Contains("Output folder exists, cleaning up", errorsAndInfos.Infos);
    }

    [TestMethod]
    public async Task CanBuildAndTestDebug() {
        Container.Resolve<IBugChaser>().MakeChaseLogEntry(nameof(CanBuildAndTestDebug));
        PutTogetherRunnerArguments("LittleThings", nameof(CanBuildAndTestDebug),
            out string executableFullName, out string arguments, out Folder workingFolder);
        IModernProcessRunner processRunner = Container.Resolve<IModernProcessRunner>();
        var errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        Assert.That.ThereWereNoErrors(errorsAndInfos);

        PutTogetherRunnerArguments("DebugBuild", nameof(CanBuildAndTestDebug),
            out executableFullName, out arguments, out workingFolder);
        errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);

        IFolder resultFolder = PakledTarget.Folder().SubFolder("src").SubFolder("TestResults");
        if (resultFolder.Exists()) {
            IFolderDeleter deleter = Container.Resolve<IFolderDeleter>();
            deleter.DeleteFolder(resultFolder);
        }
        PutTogetherRunnerArguments("RunTestsOnDebugArtifactsToTemp", nameof(CanBuildAndTestDebug),
            out executableFullName, out arguments, out workingFolder);
        errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        Assert.That.ThereWereNoErrors(errorsAndInfos);
        Assert.IsTrue(resultFolder.Exists(), $"The expected result folder does not exist: \"{resultFolder.FullName}\"");
        string resultFileName = resultFolder.FullName + @"\TestResults-Pakled.Test.trx";
        Assert.IsTrue(File.Exists(resultFileName), $"The expected result file was not created: \"{resultFileName}\"");
    }

    [TestMethod]
    public async Task CanBuildAndTestRelease() {
        Container.Resolve<IBugChaser>().MakeChaseLogEntry(nameof(CanBuildAndTestRelease));
        PutTogetherRunnerArguments("LittleThings", nameof(CanBuildAndTestRelease),
            out string executableFullName, out string arguments, out Folder workingFolder);
        IModernProcessRunner processRunner = Container.Resolve<IModernProcessRunner>();
        var errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        Assert.That.ThereWereNoErrors(errorsAndInfos);

        PutTogetherRunnerArguments("ReleaseBuild", nameof(CanBuildAndTestRelease),
            out executableFullName, out arguments, out workingFolder);
        errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);

        IFolder resultFolder = PakledTarget.Folder().SubFolder("src").SubFolder("TestResults");
        if (resultFolder.Exists()) {
            IFolderDeleter deleter = Container.Resolve<IFolderDeleter>();
            deleter.DeleteFolder(resultFolder);
        }
        PutTogetherRunnerArguments("RunTestsOnReleaseArtifactsToTemp", nameof(CanBuildAndTestRelease),
            out executableFullName, out arguments, out workingFolder);
        errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        Assert.That.ThereWereNoErrors(errorsAndInfos);
        Assert.IsTrue(resultFolder.Exists(), $"The expected result folder does not exist: \"{resultFolder.FullName}\"");
        string resultFileName = resultFolder.FullName + @"\TestResults-Pakled.Test.trx";
        Assert.IsTrue(File.Exists(resultFileName), $"The expected result file was not created: \"{resultFileName}\"");
    }

    [TestMethod]
    public async Task CanBuildCsProjToTemp() {
        Container.Resolve<IBugChaser>().MakeChaseLogEntry(nameof(CanBuildCsProjToTemp));
        PutTogetherRunnerArguments("LittleThings", nameof(CanBuildCsProjToTemp),
            out string executableFullName, out string arguments, out Folder workingFolder);
        IModernProcessRunner processRunner = Container.Resolve<IModernProcessRunner>();
        var errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        Assert.That.ThereWereNoErrors(errorsAndInfos);

        PutTogetherRunnerArguments("ReleaseBuildCsProjToTemp", nameof(CanBuildCsProjToTemp),
            out executableFullName, out arguments, out workingFolder);
        errorsAndInfos = new ErrorsAndInfos();
        await processRunner.RunProcessAsync(executableFullName, arguments, workingFolder, errorsAndInfos, CancellationToken.None);
        VerifyOutputToTemporaryFolder("Release", true, errorsAndInfos);
    }

    private void PutTogetherRunnerArguments(string target, string testCase,
            out string executableFullName, out string arguments, out Folder workingFolder) {
        ShatilayaFinder.FindShatilaya(out executableFullName, out workingFolder);
        IFolder workingFolderCopy = new Folder(System.IO.Path.GetTempPath()).SubFolder("AspenlaubTemp")
            .SubFolder(nameof(ShatilayaCommandLineTest)).SubFolder(GetType().Name).SubFolder(testCase);
        IFolderDeleter folderDeleter = Container.Resolve<IFolderDeleter>();
        if (workingFolderCopy.Exists()) {
            Assert.IsTrue(folderDeleter.CanDeleteFolder(workingFolderCopy));
            folderDeleter.DeleteFolder(workingFolderCopy);
        }

        foreach (string sourceFileName in Directory.GetFiles(workingFolder.FullName, "*.*", SearchOption.AllDirectories)) {
            string destFileName = sourceFileName.Replace(workingFolder.FullName, workingFolderCopy.FullName);
            var destPath = new Folder(destFileName.Substring(0, destFileName.LastIndexOf("\\", StringComparison.Ordinal)));
            destPath.CreateIfNecessary();
            File.Copy(sourceFileName, destFileName);
        }

        executableFullName = executableFullName.Replace(workingFolder.FullName, workingFolderCopy.FullName);
        workingFolder = new Folder(workingFolderCopy.FullName);

        IFolder folder = PakledTarget.Folder();
        arguments = $"--repository {folder.FullName} --target {target} --verbosity verbose";
    }

    private static void VerifyOutputToTemporaryFolder(string debugOrRelease, bool csProjOnly, IErrorsAndInfos errorsAndInfos) {
        Assert.That.ThereWereNoErrors(errorsAndInfos);
        const string outputFolderTag = "Output folder is: ";
        string line = errorsAndInfos.Infos.SingleOrDefault(s => s.StartsWith(outputFolderTag));
        Assert.IsFalse(string.IsNullOrEmpty(line), "Output folder could not be found");
        var outputFolder = new Folder(line.Substring(outputFolderTag.Length));
        Assert.IsTrue(outputFolder.Exists(), $"Output folder {outputFolder.FullName} does not exist");
        string expectedSuffix = @$"\src\temp\bin\{debugOrRelease}";
        Assert.EndsWith(expectedSuffix, outputFolder.FullName, $"Output folder {outputFolder.FullName} does not end with {expectedSuffix}");
        var outputFiles = Directory.GetFiles(outputFolder.FullName, "Aspenlaub.Net.GitHub.CSharp.Pakled.*", SearchOption.AllDirectories)
            .Where(x => !x.Contains("dev", StringComparison.Ordinal)).ToList();
        Assert.HasCount(csProjOnly ? 3 : 7, outputFiles);
        Assert.HasCount(csProjOnly ? 1 : 2, outputFiles.Where(x => x.EndsWith(".dll")));
        Assert.HasCount(csProjOnly ? 1 : 2, outputFiles.Where(x => x.EndsWith(".pdb")));
        Assert.HasCount(csProjOnly ? 1 : 3, outputFiles.Where(x => x.EndsWith(".json")));
    }
}