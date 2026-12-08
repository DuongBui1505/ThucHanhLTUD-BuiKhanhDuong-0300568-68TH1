using System;
using System.Collections.Generic;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_03_ThucHanh
{
    /// <summary>
    /// Slide 5-6 (C001_GetParameters): Đọc toàn bộ Instance Parameters của các đối tượng Wall trong mô hình.
    /// </summary>
    [Transaction(TransactionMode.ReadOnly)]
    public class C001_GetParameters : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            FilteredElementCollector collector = new FilteredElementCollector(doc);
            ElementCategoryFilter filter = new ElementCategoryFilter(BuiltInCategory.OST_Walls);
            IList<Element> wallList = collector.WherePasses(filter)
                                               .WhereElementIsNotElementType()
                                               .ToElements();

            if (wallList.Count == 0)
            {
                TaskDialog.Show("C001 - Get Parameters", "Không tìm thấy đối tượng Wall nào trong mô hình.");
                return Result.Succeeded;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Tổng số Walls: {wallList.Count}");
            sb.AppendLine(new string('=', 40));

            foreach (Element wall in wallList)
            {
                sb.AppendLine($"{wall.Name} :: ID = {wall.Id}");
                foreach (Parameter para in wall.Parameters)
                {
                    sb.AppendLine("  " + GetParameterInformation(para, doc, " : "));
                }
                sb.AppendLine();
            }

            TaskDialog dialog = new TaskDialog("C001 - Wall Instance Parameters")
            {
                MainInstruction = $"Đã đọc Instance Parameters của {wallList.Count} tường.",
                MainContent = sb.Length > 2500 ? sb.ToString(0, 2500) + "\n... (Đã rút gọn để hiển thị)" : sb.ToString()
            };
            dialog.Show();

            return Result.Succeeded;
        }

        private string GetParameterInformation(Parameter para, Document doc, string separator)
        {
            string defName = para.Definition?.Name ?? "Unknown";

            switch (para.StorageType)
            {
                case StorageType.Double:
                    return defName + separator + para.AsValueString();

                case StorageType.ElementId:
                    ElementId id = para.AsElementId();
                    if (id != null && id != ElementId.InvalidElementId)
                    {
                        Element refElem = doc.GetElement(id);
                        return defName + separator + (refElem != null ? refElem.Name : id.ToString());
                    }
                    return defName + separator + "-1";

                case StorageType.Integer:
                    if (IsYesNoParameter(para))
                    {
                        return defName + separator + (para.AsInteger() == 0 ? "False" : "True");
                    }
                    return defName + separator + para.AsInteger().ToString();

                case StorageType.String:
                    return defName + separator + (para.AsString() ?? string.Empty);

                default:
                    return defName + separator + "unknown parameter";
            }
        }

        private bool IsYesNoParameter(Parameter para)
        {
#if REVIT2022_OR_GREATER
            return para.Definition.GetDataType() == SpecTypeId.Boolean.YesNo;
#else
            return para.Definition.ParameterType == ParameterType.YesNo;
#endif
        }
    }
}
