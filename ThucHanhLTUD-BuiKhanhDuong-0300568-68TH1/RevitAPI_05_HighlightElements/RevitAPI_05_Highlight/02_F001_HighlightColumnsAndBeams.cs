using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_05_Highlight
{
    /// <summary>
    /// Slide 5 (Bài cộng điểm - Cách 1: Tự động / Lọc theo vùng chọn):
    /// - Nếu người dùng đã quét chọn sẵn đối tượng -> lọc ra các đối tượng là Cột hoặc Dầm, select và highlight chúng.
    /// - Nếu người dùng chưa chọn đối tượng nào -> tự động chọn (Select) toàn bộ Cột và Dầm trong mô hình và highlight chúng.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class F001_HighlightColumnsAndBeams : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            ICollection<ElementId> currentSelection = uidoc.Selection.GetElementIds();
            List<Element> targetElements = new List<Element>();
            string modeNote;

            if (currentSelection != null && currentSelection.Count > 0)
            {
                // Lọc chỉ lấy Cột và Dầm trong các đối tượng người dùng đang chọn
                foreach (ElementId id in currentSelection)
                {
                    Element elem = doc.GetElement(id);
                    if (IsColumnOrBeam(elem))
                    {
                        targetElements.Add(elem);
                    }
                }
                modeNote = "trong vùng đang chọn";
            }
            else
            {
                // Chưa chọn gì -> tự động lọc toàn bộ Cột và Dầm trong mô hình
                List<BuiltInCategory> categories = new List<BuiltInCategory>
                {
                    BuiltInCategory.OST_StructuralColumns,
                    BuiltInCategory.OST_Columns,
                    BuiltInCategory.OST_StructuralFraming
                };

                ElementMulticategoryFilter filter = new ElementMulticategoryFilter(categories);
                IList<Element> found = new FilteredElementCollector(doc)
                    .WherePasses(filter)
                    .WhereElementIsNotElementType()
                    .ToElements();

                targetElements.AddRange(found);
                modeNote = "trong toàn bộ mô hình";
            }

            if (targetElements.Count == 0)
            {
                TaskDialog.Show(
                    "Highlight Columns & Beams",
                    $"Không tìm thấy đối tượng Cột hoặc Dầm nào {modeNote}.");
                return Result.Cancelled;
            }

            int columnCount = 0;
            int beamCount = 0;
            List<ElementId> highlightIds = new List<ElementId>();

            foreach (Element elem in targetElements)
            {
                elements.Insert(elem);
                highlightIds.Add(elem.Id);

                if (IsBeam(elem))
                    beamCount++;
                else
                    columnCount++;
            }

            // Chọn (Select) trực tiếp các Cột và Dầm tìm được trên màn hình Revit
            uidoc.Selection.SetElementIds(highlightIds);

            message = $"Please check the highlighted elements ({modeNote}):\n" +
                      $"- Structural/Architectural Columns (Cột): {columnCount}\n" +
                      $"- Structural Framing / Beams (Dầm): {beamCount}\n" +
                      $"- Tổng cộng: {targetElements.Count} đối tượng.";

            return Result.Failed;
        }

        private static bool IsColumnOrBeam(Element elem)
        {
            if (elem?.Category == null) return false;
            ElementId catId = elem.Category.Id;

            return catId == new ElementId(BuiltInCategory.OST_StructuralColumns)
                || catId == new ElementId(BuiltInCategory.OST_Columns)
                || catId == new ElementId(BuiltInCategory.OST_StructuralFraming);
        }

        private static bool IsBeam(Element elem)
        {
            if (elem?.Category == null) return false;
            return elem.Category.Id == new ElementId(BuiltInCategory.OST_StructuralFraming);
        }
    }
}
