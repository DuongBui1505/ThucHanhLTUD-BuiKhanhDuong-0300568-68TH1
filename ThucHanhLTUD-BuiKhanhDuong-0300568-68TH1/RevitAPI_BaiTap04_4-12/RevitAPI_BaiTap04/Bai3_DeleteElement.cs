using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace E003_Delete_Element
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
                TaskDialog.Show("Bai 3 - Canh bao", "Vui lòng chọn ít nhất 1 đối tượng cần xóa trước khi chạy lệnh!");
                return Result.Cancelled;
            }

            List<ElementId> deletedTotal = new List<ElementId>();

            using (Transaction trans = new Transaction(doc, "Delete element"))
            {
                trans.Start();

                foreach (ElementId elemId in ids)
                {
                    // Kiem tra doi tuong con ton tai (tranh loi neu da bi xoa kem theo doi tuong cha nhu Tuong -> Cua)
                    if (doc.GetElement(elemId) == null) continue;

                    ICollection<ElementId> deletedItems = doc.Delete(elemId);
                    foreach (ElementId id in deletedItems)
                    {
                        deletedTotal.Add(id);
                    }
                }

                trans.Commit();
            }

            TaskDialog.Show("Bai 3 - Xoa doi tuong", $"Bạn đã xóa {deletedTotal.Count} đối tượng, bao gồm cả đối tượng invisible");
            return Result.Succeeded;
        }
    }
}
