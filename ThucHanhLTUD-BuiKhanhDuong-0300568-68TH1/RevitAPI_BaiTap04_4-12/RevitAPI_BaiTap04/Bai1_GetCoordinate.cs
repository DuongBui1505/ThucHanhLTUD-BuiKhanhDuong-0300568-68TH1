using System.Collections.Generic;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace E001_GetCoordinate
{
    [Transaction(TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            Selection selElement = uidoc.Selection;

            ICollection<ElementId> selectedIds = selElement.GetElementIds();
            if (selectedIds.Count == 0)
            {
                TaskDialog.Show("Bai 1 - Canh bao", "Vui lòng quét chọn các đối tượng trong mô hình trước khi chạy lệnh!");
                return Result.Cancelled;
            }

            StringBuilder strTemp = new StringBuilder();
            foreach (ElementId eleId in selectedIds)
            {
                Element elem = doc.GetElement(eleId);
                if (elem == null || elem.Category == null) continue;

                string catName = elem.Category.Name;
                strTemp.AppendLine("Đây là đối tượng " + catName);

                if (catName == "Walls" ||
                    catName == "Structural Columns" ||
                    catName == "Structural Framing" ||
                    catName == "Doors" ||
                    catName == "Windows")
                {
                    strTemp.AppendLine(GetCoordinateString(elem));
                }
            }

            TaskDialog.Show("Bai 1 - Lay toa do (Location)", strTemp.ToString());
            return Result.Succeeded;
        }

        private string GetCoordinateString(Element elem)
        {
            string position = "default";

            LocationPoint locationPoint = elem.Location as LocationPoint;
            if (locationPoint != null)
            {
                XYZ point = locationPoint.Point;
                position = "Point" + point.ToString();
            }

            LocationCurve locationCurve = elem.Location as LocationCurve;
            if (locationCurve != null && locationCurve.Curve != null && locationCurve.Curve.IsBound)
            {
                Curve curve = locationCurve.Curve;
                XYZ startPoint = curve.GetEndPoint(0);
                XYZ endPoint = curve.GetEndPoint(1);
                position = "Start Point: " + startPoint.ToString() + "\nEnd Point: " + endPoint.ToString();
            }

            return position;
        }
    }
}
