using System.Threading.Tasks;
using Box.V2;
using Box.V2.Models;
using DecisionsFramework.Design.Flow;
using DecisionsFramework.ServiceLayer;

namespace Decisions.Box.Steps;

[AutoRegisterMethodsOnClass(true, "Integration/Box/Folders")]
public class FolderSteps
{
    public FolderItem CreateFolder(string folderName, string parentFolderId)
    {
        BoxClient client = ModuleSettingsAccessor<BoxSettings>.GetSettings().GetClient();
        
        BoxFolderRequest request = new BoxFolderRequest()
        {
            Name = folderName,
            Parent = new BoxRequestEntity() { Id = parentFolderId }
        };

        Task<BoxFolder> t = Task.Run(() => client.FoldersManager.CreateAsync(request));
        t.Wait();

        return BoxItemHelper.ToFolderItem(t.Result);
    }

    public FolderItem[] GetFolderList(string folderId)
    {
        BoxClient client = ModuleSettingsAccessor<BoxSettings>.GetSettings().GetClient();

        Task<FolderItem[]> t = Task.Run(() => BoxItemHelper.GetItemsAsync(client.FoldersManager, folderId, "folder"));
        t.Wait();
        
        return t.Result;
    }
}