using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_05_Highlight
{
    /// <summary>
    /// Slide 4 (F001_ErrorMessage):
    /// Lọc các đối tượng Wall trong vùng đang chọn (Selection) và highlight chúng bằng cách trả về Result.Failed.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class F001_HighlightWalls : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();

            int wallCount = 0;
            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                Wall wall = elem as Wall;
                if (wall != null)
                {
                    elements.Insert(elem);
                    wallCount++;
                }
            }

            if (wallCount == 0)
            {
                TaskDialog.Show(
                    "F001 - Highlight Walls",
                    "Chưa có đối tượng Wall nào được chọn.\nHãy chọn một hoặc nhiều bức tường trên mô hình rồi chạy lại lệnh.");
                return Result.Cancelled;
            }

            message = $"Please check the highlighted wall elements ({wallCount} walls).";
            return Result.Failed;
        }
    }
}
