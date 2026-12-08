using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_03_ThucHanh
{
    /// <summary>
    /// Slide 19-20: Gán giá trị cho Parameter "Note" của các đối tượng đang được lựa chọn.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class C003_SetParameters : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            ICollection<ElementId> selectedIds = uidoc.Selection.GetElementIds();

            if (selectedIds == null || selectedIds.Count == 0)
            {
                TaskDialog.Show("C003 - Set Parameters", "Vui lòng chọn ít nhất 1 đối tượng (Wall) trước khi chạy lệnh.");
                return Result.Cancelled;
            }

            int updatedCount = 0;

            using (Transaction trans = new Transaction(doc, "Set values for Note parameter"))
            {
                trans.Start();

                int k = 1;
                foreach (ElementId eleId in selectedIds)
                {
                    if (SetNoteValue(k, eleId, doc))
                    {
                        updatedCount++;
                    }
                    k++;
                }

                trans.Commit();
            }

            TaskDialog.Show("C003 - Set Parameters",
                $"Set dữ liệu thành công cho {updatedCount}/{selectedIds.Count} đối tượng được chọn.");

            return Result.Succeeded;
        }

        private bool SetNoteValue(int k, ElementId eleId, Document doc)
        {
            string noteText = $"Đây là đối tượng thứ {k} đã được lựa chọn";
            Element ele = doc.GetElement(eleId);
            if (ele == null) return false;

            Parameter para = ele.LookupParameter("Note");
            if (para != null && !para.IsReadOnly)
            {
                return para.Set(noteText);
            }
            return false;
        }
    }
}
