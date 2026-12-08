using System.Collections.Generic;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_05_Geometry
{
    [Transaction(TransactionMode.Manual)]
    public class F002_WallGeometry : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();

            if (ids == null || ids.Count == 0)
            {
                TaskDialog.Show("F002 - Wall Geometry", "Vui lòng chọn ít nhất 1 đối tượng Wall trước khi chạy lệnh.");
                return Result.Cancelled;
            }

            int wallCount = 0;
            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                Wall wall = elem as Wall;
                if (wall != null)
                {
                    GetFacesAndEdges(wall);
                    wallCount++;
                }
            }

            if (wallCount == 0)
            {
                TaskDialog.Show("F002 - Wall Geometry", "Các đối tượng bạn chọn không có Wall nào.");
            }

            return Result.Succeeded;
        }

        private void GetFacesAndEdges(Wall wall)
        {
            Options opt = new Options();
            GeometryElement geomElem = wall.get_Geometry(opt);

            int totalFaces = 0;
            int totalEdges = 0;

            if (geomElem != null)
            {
                foreach (GeometryObject geomObj in geomElem)
                {
                    Solid geomSolid = geomObj as Solid;
                    if (geomSolid != null && geomSolid.Faces.Size > 0)
                    {
                        foreach (Face geomFace in geomSolid.Faces)
                        {
                            totalFaces++;
                        }
                        foreach (Edge geomEdge in geomSolid.Edges)
                        {
                            totalEdges++;
                        }
                    }
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("Wall ID: ").AppendLine(wall.Id.ToString());
            sb.Append("Bức tường này gồm có ")
              .Append(totalEdges)
              .Append(" cạnh và ")
              .Append(totalFaces)
              .Append(" mặt.");

            TaskDialog.Show("F002 - Wall Geometry", sb.ToString());
        }
    }
}
