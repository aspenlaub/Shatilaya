using System;
using System.Threading;
using Aspenlaub.Net.GitHub.CSharp.Fusion;
using Aspenlaub.Net.GitHub.CSharp.Gitty;
using Aspenlaub.Net.GitHub.CSharp.Gitty.Extensions;
using Aspenlaub.Net.GitHub.CSharp.Gitty.Interfaces;
using Aspenlaub.Net.GitHub.CSharp.Gitty.TestUtilities;
using Aspenlaub.Net.GitHub.CSharp.Krus.Components;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Entities;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Extensions;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Helpers;
using Aspenlaub.Net.GitHub.CSharp.Pegh.Interfaces;
using Aspenlaub.Net.GitHub.CSharp.Skladasu.Entities;
using Autofac;
using LibGit2Sharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Aspenlaub.Net.GitHub.CSharp.Shatilaya.Test;

public class ShatilayaTestBase {
    protected TestTargetFolder PakledTarget = new(nameof(ShatilayaContextTest), "");
    protected IContainer Container = new ContainerBuilder().Build();

    [TestInitialize]
    public void Initialize() {
        PakledTarget = new TestTargetFolder(nameof(ShatilayaContextTest), "Pakled");
        Container = new ContainerBuilder()
            .UseGittyTestUtilities()
            .UseFusionNuclideProtchAndGitty("Shatilaya")
            .UseKrus("Shatilaya")
            .Build();
        Cleanup();
        const string url = "https://github.com/aspenlaub/Pakled.git";
        var errorsAndInfos = new ErrorsAndInfos();
        Container.Resolve<IGitUtilities>().Clone(url, "master", PakledTarget.Folder(),
            new CloneOptions { BranchName = "master" }, true, errorsAndInfos);
        Assert.IsEmpty(errorsAndInfos.Errors, errorsAndInfos.ErrorsPlusRelevantInfos());
        Container.Resolve<IGitUtilities>().Pull(PakledTarget.Folder(), "Shatilaya tester", "shatilayatester@aspenlaub.net");
    }

    [TestCleanup]
    public void Cleanup() {
        IFolder folder = new Folder(System.IO.Path.GetTempPath()).SubFolder("AspenlaubTemp").SubFolder(GetType().Name);
        IFolderDeleter folderDeleter = Container.Resolve<IFolderDeleter>();
        for (int i = 0; i < 4 && folder.Exists(); i++) {
            try {
                Wait.Until(() => folderDeleter.CanDeleteFolder(folder), TimeSpan.FromMinutes(1));
                folderDeleter.DeleteFolder(folder);
            } catch {
                // ignored
            }

            Thread.Sleep(TimeSpan.FromSeconds(4));
        }

        if (!PakledTarget.Exists()) {
            return;
        }

        for (int i = 0; i < 4 ; i ++) {
            try {
                PakledTarget.Delete();
                return;
            } catch {
                // ignored
            }

            Thread.Sleep(TimeSpan.FromSeconds(4));
        }

        PakledTarget.Delete();
    }
}
