using ChineseArtwork.Models;

namespace ChineseArtwork.Services.Interfaces
{
    public interface IImageService
    {
        /// <summary>檢查上傳的檔案能不能當圖片使用；可以時回傳 null，否則回傳原因</summary>
        Task<string?> FindProblemAsync(IFormFile file);

        /// <summary>存到 /upload/images/{folder}/{name}{副檔名}，回傳網址路徑；不會覆蓋既有檔案</summary>
        Task<string> StoreAsync(IFormFile file, string folder, string name);

        /// <summary>
        /// 前台使用者上傳的頭像與印章：縮小、去掉拍攝資訊並轉成 PNG，存到 /upload/images/{folder}/，回傳網址路徑。
        /// 上傳前要先以 FindProblemAsync 檢查。
        /// </summary>
        Task<string> StoreResizedAsync(IFormFile file, string folder);

        /// <summary>藝術家作品的照片：縮到長邊 1600、去掉拍攝資訊並轉成 JPEG，存到 /upload/images/{folder}/，回傳網址路徑</summary>
        Task<string> StorePhotoAsync(IFormFile file, string folder);

        /// <summary>刪除 StoreResizedAsync 存的圖片；其他來源的路徑不動</summary>
        void DeleteResized(string? path, string folder);

        Task<ImageResponseModel> SaveImageAsync(ImageUploadRequest request);
    }
}
