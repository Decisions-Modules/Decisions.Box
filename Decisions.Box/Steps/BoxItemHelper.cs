using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Box.V2.Managers;
using Box.V2.Models;

namespace Decisions.Box.Steps;

internal static class BoxItemHelper
{
    private const int SinglePageLimit = 500;
    private const int MaxPageLimit = 1000;

    internal static async Task<FolderItem[]> GetItemsAsync(IBoxFoldersManager foldersManager, string folderId, string itemType)
    {
        BoxCollection<BoxItem> firstPage = await foldersManager.GetFolderItemsAsync(folderId, BoxItemHelper.SinglePageLimit, 0);
        List<BoxItem> items = firstPage.Entries;

        // Existing flows may rely on the item order of the single-page request, so only larger folders use marker paging.
        // Box does not guarantee that offset paging works for high offsets.
        if (firstPage.TotalCount > BoxItemHelper.SinglePageLimit)
        {
            BoxCollectionMarkerBased<BoxItem> allItems =
                await foldersManager.GetFolderItemsMarkerBasedAsync(folderId, BoxItemHelper.MaxPageLimit, autoPaginate: true);
            items = allItems.Entries;
        }

        return items.Where(item => item.Type == itemType).Select(BoxItemHelper.ToFolderItem).ToArray();
    }

    internal static FolderItem ToFolderItem(BoxItem item)
    {
        return new FolderItem()
        {
            name = item.Name,
            etag = item.ETag,
            id = item.Id,
            sequence_id = item.SequenceId,
            type = item.Type,
        };
    }
}
