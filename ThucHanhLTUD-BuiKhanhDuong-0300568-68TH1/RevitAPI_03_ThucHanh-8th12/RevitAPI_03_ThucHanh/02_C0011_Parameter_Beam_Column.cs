using System;
using System.Collections.Generic;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_03_ThucHanh
{
    /// <summary>
    /// Slide 10-12 (C0011_Parameter_Beam_Column): Đọc Type Parameters (b, h) của Structural Columns và Beams (Structural Framing).
    /// </summary>
    [Transaction(TransactionMode.ReadOnly)]
    public class C0011_Parameter_Beam_Column : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            StringBuilder output = new StringBuilder();

            // 1. Lấy thông tin Structural Columns
            AppendSectionInfo(doc, BuiltInCategory.OST_StructuralColumns, "Structural Column", output);

            output.AppendLine(new string('-', 40));

            // 2. Lấy thông tin Structural Framing (Beams)
            AppendSectionInfo(doc, BuiltInCategory.OST_StructuralFraming, "Structural Beam", output);

            TaskDialog.Show("C0011 - Type Parameters (Columns & Beams)", output.ToString());
            return Result.Succeeded;
        }

        private void AppendSectionInfo(Document doc, BuiltInCategory category, string label, StringBuilder output)
        {
            IList<Element> elemList = new FilteredElementCollector(doc)
                .OfCategory(category)
                .WhereElementIsNotElementType()
                .ToElements();

            output.AppendLine($"Tất cả các {label} trong BIM model: {elemList.Count}");

            foreach (Element elem in elemList)
            {
                ElementType type = doc.GetElement(elem.GetTypeId()) as ElementType;
                output.AppendLine($"ID: {elem.Id} ({type?.Name ?? elem.Name})");

                if (type != null)
                {
                    Parameter paramH = type.LookupParameter("h");
                    Parameter paramB = type.LookupParameter("b");

                    string hText = paramH != null ? $"{ChangeUnitFeetToMillimeter(paramH.AsDouble())} mm" : "N/A";
                    string bText = paramB != null ? $"{ChangeUnitFeetToMillimeter(paramB.AsDouble())} mm" : "N/A";

                    output.AppendLine($"  h = {hText}");
                    output.AppendLine($"  b = {bText}");
                }
                output.AppendLine();
            }
        }

        private static double ChangeUnitFeetToMillimeter(double valueInFeet)
        {
#if REVIT2022_OR_GREATER
            return Math.Round(UnitUtils.ConvertFromInternalUnits(valueInFeet, UnitTypeId.Millimeters), 2);
#else
            return Math.Round(UnitUtils.Convert(valueInFeet, DisplayUnitType.DUT_DECIMAL_FEET, DisplayUnitType.DUT_MILLIMETERS), 2);
#endif
        }
    }
}
