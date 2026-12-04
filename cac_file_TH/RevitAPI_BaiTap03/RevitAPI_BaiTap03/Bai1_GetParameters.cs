using System.Collections.Generic;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace C001_GetParameters
{
    [Transaction(TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            FilteredElementCollector collector = new FilteredElementCollector(doc);
            ElementCategoryFilter filter = new ElementCategoryFilter(BuiltInCategory.OST_Walls);
            IList<Element> wallList = collector.WherePasses(filter).WhereElementIsNotElementType().ToElements();

            StringBuilder sb = new StringBuilder();
            foreach (Element wall in wallList)
            {
                sb.AppendLine($"=== {wall.Name} :: ID {wall.Id} ===");
                foreach (Parameter para in wall.Parameters)
                {
                    sb.AppendLine(GetParameterInformation(para, doc, ": "));
                }
                sb.AppendLine();
            }

            TaskDialog.Show("Bai 1 - Wall Instance Parameters", sb.ToString());
            return Result.Succeeded;
        }

        private string GetParameterInformation(Parameter para, Document doc, string separator)
        {
            string defName = para.Definition.Name;

            switch (para.StorageType)
            {
                case StorageType.Double:
                    return defName + separator + para.AsValueString();

                case StorageType.ElementId:
                    ElementId id = para.AsElementId();
                    if (id != ElementId.InvalidElementId)
                    {
                        Element elem = doc.GetElement(id);
                        return defName + separator + (elem != null ? elem.Name : id.ToString());
                    }
                    return defName + separator + "-1";

                case StorageType.Integer:
#if REVIT_2021_OR_OLDER
                    bool isYesNo = para.Definition.ParameterType == ParameterType.YesNo;
#else
                    bool isYesNo = para.Definition.GetDataType() == SpecTypeId.Boolean.YesNo;
#endif
                    if (isYesNo)
                    {
                        return defName + separator + (para.AsInteger() == 0 ? "False" : "True");
                    }
                    return defName + separator + para.AsInteger().ToString();

                case StorageType.String:
                    return defName + separator + para.AsString();

                default:
                    return defName + separator + "unknown parameter";
            }
        }
    }
}
