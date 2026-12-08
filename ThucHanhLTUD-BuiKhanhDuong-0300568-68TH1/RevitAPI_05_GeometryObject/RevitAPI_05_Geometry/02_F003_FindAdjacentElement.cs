using System;
using System.Collections.Generic;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_05_Geometry
{
    [Transaction(TransactionMode.Manual)]
    public class F003_FindAdjacentElement : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;

            if (ids == null || ids.Count == 0)
            {
                TaskDialog.Show("F003 - Adjacent Elements", "Vui lòng chọn ít nhất 1 đối tượng trước khi chạy lệnh.");
                return Result.Cancelled;
            }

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
                    .WhereElementIsNotElementType()
                    .ToElements();

                string catName = elem.Category != null ? elem.Category.Name : "Unknown";
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"This element is a {catName}, The element id is: {elem.Id}, the element name is: {elem.Name}, The adjacent elements are:");

                foreach (Element eleFiltered in intersects)
                {
                    try
                    {
                        string filteredCat = eleFiltered.Category != null ? eleFiltered.Category.Name : "Unknown";
                        sb.AppendLine($"{filteredCat}\tid:{eleFiltered.Id}\tname:{eleFiltered.Name}");
                    }
                    catch (Exception)
                    {
                    }
                }

                TaskDialog.Show("F003 - Find Adjacent Elements", sb.ToString());
            }

            return Result.Succeeded;
        }
    }
}
