using System.Drawing;


namespace HoughTransform.Models
{
    internal class HoughResult
    {
        public Bitmap Image { get; set; }

        HoughResult(Bitmap img)
        {
            Image = img;
        }
    }
}
