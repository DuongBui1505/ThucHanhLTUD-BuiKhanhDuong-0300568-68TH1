using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace RevitAPI_05_Highlight
{
    /// <summary>
    /// Bộ lọc Selection chỉ cho phép chuột chọn Cột (Columns / Structural Columns) và Dầm (Structural Framing).
    /// </summary>
    public class ColumnBeamSelectionFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem)
        {
            if (elem?.Category == null) return false;
            ElementId catId = elem.Category.Id;

            return catId == new ElementId(BuiltInCategory.OST_StructuralColumns)
                || catId == new ElementId(BuiltInCategory.OST_Columns)
                || catId == new ElementId(BuiltInCategory.OST_StructuralFraming);
        }

        public bool AllowReference(Reference reference, XYZ position)
        {
            return false;
        }
    }

    /// <summary>
    /// Slide 5 (Bài cộng điểm - Cách 2: Chọn trực tiếp bằng chuột với ISelectionFilter):
    /// Cho phép người dùng quét/click chọn CHỈ các đối tượng Cột hoặc Dầm (bỏ qua tường, sàn, cửa...),
    /// bấm Finish để highlight các đối tượng đã chọn bằng Result.Failed.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class F001_PickAndHighlightColumnsBeams : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            IList<Reference> pickedRefs;
            try
            {
                pickedRefs = uidoc.Selection.PickObjects(
                    ObjectType.Element,
                    new ColumnBeamSelectionFilter(),
                    "Chọn các đối tượng Cột hoặc Dầm cần highlight, sau đó bấm Finish trên thanh công cụ.");
            }
            catch (OperationCanceledException)
            {
                // Người dùng nhấn ESC để hủy chọn
                return Result.Cancelled;
            }

            if (pickedRefs == null || pickedRefs.Count == 0)
            {
                return Result.Cancelled;
            }

            int columnCount = 0;
            int beamCount = 0;
            List<ElementId> pickedIds = new List<ElementId>();

            foreach (Reference r in pickedRefs)
            {
                Element elem = doc.GetElement(r);
                if (elem == null) continue;

                elements.Insert(elem);
                pickedIds.Add(elem.Id);

                if (elem.Category != null &&
                    elem.Category.Id == new ElementId(BuiltInCategory.OST_StructuralFraming))
                {
                    beamCount++;
                }
                else
                {
                    columnCount++;
                }
            }

            uidoc.Selection.SetElementIds(pickedIds);

            message = $"Please check the highlighted Columns & Beams:\n" +
                      $"- Cột (Columns): {columnCount}\n" +
                      $"- Dầm (Beams): {beamCount}\n" +
                      $"- Tổng cộng: {pickedIds.Count} đối tượng.";

            return Result.Failed;
        }
    }
}
