using System.Collections.Generic;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace E004_MoveElement
{
    [Transaction(TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;

            if (ids.Count == 0)
            {
                TaskDialog.Show("Bai 4 - Canh bao", "Vui lòng chọn cột, tường hoặc dầm cần di chuyển trước khi chạy lệnh!");
                return Result.Cancelled;
            }

            StringBuilder sb = new StringBuilder();
            XYZ translationVector = new XYZ(10, 10, 0);

            using (Transaction trans = new Transaction(doc, "Move selected elements"))
            {
                trans.Start();

                foreach (ElementId elemId in ids)
                {
                    Element elem = doc.GetElement(elemId);
                    if (elem == null) continue;

                    sb.AppendLine($"=== {elem.Name} (ID: {elem.Id}) ===");
                    sb.AppendLine(MoveElement(elem, translationVector));
                }

                trans.Commit();
            }

            TaskDialog.Show("Bai 4 - Di chuyen doi tuong", sb.ToString());
            return Result.Succeeded;
        }

        private string MoveElement(Element elem, XYZ translationVector)
        {
            StringBuilder sb = new StringBuilder();
            LocationPoint ptLocation = null;
            LocationCurve lineLocation = null;

            FamilyInstance fm = elem as FamilyInstance;
            if (fm != null)
            {
                ptLocation = fm.Location as LocationPoint;
                lineLocation = fm.Location as LocationCurve;
            }

            Wall wall = elem as Wall;
            if (wall != null)
            {
                lineLocation = wall.Location as LocationCurve;
            }

            if (ptLocation != null)
            {
                // Doi tuong dang Point: Column, Door, Window...
                XYZ oldPlace = ptLocation.Point;
                ptLocation.Move(translationVector);
                XYZ newPlace = ptLocation.Point;

                sb.AppendLine("Tọa độ TRƯỚC KHI dịch chuyển:");
                sb.AppendLine(oldPlace.ToString());
                sb.AppendLine("Tọa độ SAU KHI dịch chuyển:");
                sb.AppendLine(newPlace.ToString());
            }
            else if (lineLocation != null && lineLocation.Curve != null && lineLocation.Curve.IsBound)
            {
                // Doi tuong dang Curve: Wall, Beam...
                Curve oldCurve = lineLocation.Curve;
                XYZ oldPlace1 = oldCurve.GetEndPoint(0);
                XYZ oldPlace2 = oldCurve.GetEndPoint(1);

                lineLocation.Move(translationVector);

                Curve newCurve = lineLocation.Curve;
                XYZ newPlace1 = newCurve.GetEndPoint(0);
                XYZ newPlace2 = newCurve.GetEndPoint(1);

                sb.AppendLine("Tọa độ của điểm start point TRƯỚC KHI di chuyển:");
                sb.AppendLine(oldPlace1.ToString());
                sb.AppendLine("Tọa độ của điểm start point SAU KHI di chuyển:");
                sb.AppendLine(newPlace1.ToString());
                sb.AppendLine("Tọa độ của điểm end point TRƯỚC KHI di chuyển:");
                sb.AppendLine(oldPlace2.ToString());
                sb.AppendLine("Tọa độ của điểm end point SAU KHI di chuyển:");
                sb.AppendLine(newPlace2.ToString());
            }
            else
            {
                sb.AppendLine("Đối tượng này không phải FamilyInstance hoặc Wall có LocationPoint/LocationCurve.");
            }

            return sb.ToString();
        }
    }
}
