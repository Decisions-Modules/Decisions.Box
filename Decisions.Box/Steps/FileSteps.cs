using System;
using System.IO;
using System.Threading.Tasks;
using Box.V2;
using Box.V2.Models;
using DecisionsFramework.Data.DataTypes;
using DecisionsFramework.Design.Flow;
using DecisionsFramework.ServiceLayer;

namespace Decisions.Box.Steps;

[AutoRegisterMethodsOnClass(true, "Integration/Box/Files")]
public class FileSteps
{
    public FolderItem UploadFile(FileData fileData, string parentFolderId)
    {
        BoxClient client = ModuleSettingsAccessor<BoxSettings>.GetSettings().GetClient();
        
        Stream file = new MemoryStream(fileData.Contents);
        var fileRequest = new BoxFileRequest
        {
            Name = fileData.FileName,
            Parent = new BoxFolderRequest { Id = parentFolderId }
        };

        Task<BoxFile> t = Task.Run(() => client.FilesManager.UploadAsync(fileRequest, file));
        t.Wait();

        return BoxItemHelper.ToFolderItem(t.Result);
    }

    public FileData DownloadFile(string fileId, string fileName)
    {
        BoxClient client = ModuleSettingsAccessor<BoxSettings>.GetSettings().GetClient();

        Task<Byte[]> t = Task.Run(async () =>
        {
            Stream fileStream = await client.FilesManager.DownloadAsync(fileId);

            using var memoryStream = new MemoryStream();
            await fileStream.CopyToAsync(memoryStream);
            return memoryStream.ToArray();
        });
        t.Wait();

        return new FileData(fileName, t.Result);
    }

    public FolderItem[] GetFileList(string folderId)
    {
        BoxClient client = ModuleSettingsAccessor<BoxSettings>.GetSettings().GetClient();

        Task<FolderItem[]> t = Task.Run(() => BoxItemHelper.GetItemsAsync(client.FoldersManager, folderId, "file"));
        t.Wait();

        return t.Result;
    }
}