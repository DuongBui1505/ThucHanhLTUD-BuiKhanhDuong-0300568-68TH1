using System.Collections.Generic;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_05_Geometry
{
    [Transaction(TransactionMode.Manual)]
    public class F003_FindAdjacentElement_Filtered : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;

            if (ids == null || ids.Count == 0)
            {
                TaskDialog.Show("F003 - Adjacent Elements (Filtered)", "Vui lòng chọn ít nhất 1 đối tượng trước khi chạy lệnh.");
                return Result.Cancelled;
            }

            List<BuiltInCategory> targetCategories = new List<BuiltInCategory>
            {
                BuiltInCategory.OST_StructuralFraming,
                BuiltInCategory.OST_StructuralColumns,
                BuiltInCategory.OST_Floors
            };
            ElementMulticategoryFilter catFilter = new ElementMulticategoryFilter(targetCategories);

            foreach (ElementId elementId in ids)
            {
                Element elem = doc.GetElement(elementId);
                if (elem == null) continue;

                BoundingBoxXYZ bbx = elem.get_BoundingBox(null);
                if (bbx == null) continue;

                Outline outline = new Outline(bbx.Min, bbx.Max);
                BoundingBoxIntersectsFilter filterIntersection = new BoundingBoxIntersectsFilter(outline);

                IList<Element> intersects = new FilteredElementCollector(doc)
                    .WherePasses(filterIntersection)
                    .WherePasses(catFilter)
                    .WhereElementIsNotElementType()
                    .Excluding(new List<ElementId> { elem.Id })
                    .ToElements();

                string catName = elem.Category != null ? elem.Category.Name : "Unknown";
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"This element is a {catName},");
                sb.AppendLine($"The element id is: {elem.Id},");
                sb.AppendLine($"the element name is: {elem.Name},");
                sb.AppendLine("The adjacent elements (Beams / Columns / Floors) are:");

                if (intersects.Count == 0)
                {
                    sb.AppendLine("(Không có đối tượng dầm, cột hoặc sàn nào nằm lân cận)");
                }
                else
                {
                    foreach (Element eleFiltered in intersects)
                    {
                        string filteredCat = eleFiltered.Category != null ? eleFiltered.Category.Name : "Unknown";
                        sb.AppendLine($"{filteredCat}\tid:{eleFiltered.Id}\tname:{eleFiltered.Name}");
                    }
                }

                TaskDialog.Show("F003 - Adjacent Elements (Filtered)", sb.ToString());
            }

            return Result.Succeeded;
        }
    }
}
