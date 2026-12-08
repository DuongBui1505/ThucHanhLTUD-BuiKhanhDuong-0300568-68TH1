using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_03_ThucHanh
{
    /// <summary>
    /// Slide 21-24 (D001_SaveText): Xuất BaseConstraint, Volume, Area, Length của các Wall được chọn ra file Result.txt.
    /// </summary>
    [Transaction(TransactionMode.ReadOnly)]
    public class D001_SaveText : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();

            if (ids == null || ids.Count == 0)
            {
                TaskDialog.Show("D001 - Save Text", "Vui lòng chọn ít nhất 1 Wall để xuất dữ liệu.");
                return Result.Cancelled;
            }

            string outputPath;
            if (!string.IsNullOrEmpty(doc.PathName))
            {
                string folder = Path.GetDirectoryName(doc.PathName);
                outputPath = Path.Combine(folder, "Result.txt");
            }
            else
            {
                outputPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "Result.txt");
            }

            int exportedCount = 0;

            using (StreamWriter sw = new StreamWriter(outputPath, false, Encoding.UTF8))
            {
                sw.WriteLine("BaseConstraint\tVolume\tArea\tLength");

                foreach (ElementId elemId in ids)
                {
                    Wall wall = doc.GetElement(elemId) as Wall;
                    if (wall == null) continue;

                    string baseConstraint = FindBaseConstraint(wall, doc);
                    double volume = FindDoubleParameter(wall, BuiltInParameter.HOST_VOLUME_COMPUTED, "Volume");
                    double area = FindDoubleParameter(wall, BuiltInParameter.HOST_AREA_COMPUTED, "Area");
                    double length = FindDoubleParameter(wall, BuiltInParameter.CURVE_ELEM_LENGTH, "Length");

                    sw.WriteLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0}\t{1}\t{2}\t{3}",
                        baseConstraint, volume, area, length));

                    exportedCount++;
                }
            }

            TaskDialog.Show("D001 - Save Text",
                $"Đã lưu file dữ liệu của {exportedCount} tường thành công!\nĐường dẫn: {outputPath}");

            return Result.Succeeded;
        }

        private string FindBaseConstraint(Element elem, Document doc)
        {
            Parameter p = elem.get_Parameter(BuiltInParameter.WALL_BASE_CONSTRAINT)
                       ?? elem.LookupParameter("Base Constraint");
            if (p == null) return "N/A";

            ElementId id = p.AsElementId();
            if (id != null && id != ElementId.InvalidElementId)
            {
                Element level = doc.GetElement(id);
                if (level != null) return level.Name;
            }
            return "N/A";
        }

        private double FindDoubleParameter(Element elem, BuiltInParameter bip, string fallbackName)
        {
            Parameter p = elem.get_Parameter(bip) ?? elem.LookupParameter(fallbackName);
            return p != null ? p.AsDouble() : 0.0;
        }
    }
}
