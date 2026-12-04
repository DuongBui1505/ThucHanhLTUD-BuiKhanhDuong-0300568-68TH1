using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace E005_WallLocationParameters
{
    [Transaction(TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        private static readonly string[] ParamNames =
        {
            "ElementID",
            "Position_X1",
            "Position_Y1",
            "Position_Z1",
            "Position_X2",
            "Position_Y2",
            "Position_Z2"
        };

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            string sharedParamPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "ShareParameter_Bai04.txt"
            );

            // Buoc 1: Tao va gan 7 Shared Parameter kieu Text cho category Walls
            using (Transaction t1 = new Transaction(doc, "Create Wall Location Parameters"))
            {
                t1.Start();

                if (!File.Exists(sharedParamPath))
                {
                    using (FileStream fs = File.Create(sharedParamPath)) { }
                }

                doc.Application.SharedParametersFilename = sharedParamPath;
                DefinitionFile defFile = doc.Application.OpenSharedParameterFile();

                BindWallParameters(uidoc.Application, defFile);

                t1.Commit();
            }

            // Buoc 2: Lay danh sach tuong dang chon; neu chua chon gi thi lay tat ca tuong trong mo hinh
            ICollection<ElementId> selectedIds = uidoc.Selection.GetElementIds();
            List<Wall> walls = new List<Wall>();

            if (selectedIds.Count > 0)
            {
                foreach (ElementId id in selectedIds)
                {
                    if (doc.GetElement(id) is Wall w)
                    {
                        walls.Add(w);
                    }
                }
            }

            if (walls.Count == 0)
            {
                walls = new FilteredElementCollector(doc)
                    .OfClass(typeof(Wall))
                    .Cast<Wall>()
                    .ToList();
            }

            if (walls.Count == 0)
            {
                TaskDialog.Show("Bai 5 - Thong bao", "Không tìm thấy bức tường nào trong mô hình.");
                return Result.Cancelled;
            }

            // Buoc 3: Ghi gia tri ElementID va toa do 2 diem dau/cuoi vao 7 truong Text
            int updatedCount = 0;
            using (Transaction t2 = new Transaction(doc, "Write Wall Location Data"))
            {
                t2.Start();

                foreach (Wall wall in walls)
                {
                    LocationCurve locCurve = wall.Location as LocationCurve;
                    if (locCurve == null || locCurve.Curve == null || !locCurve.Curve.IsBound) continue;

                    XYZ p1 = locCurve.Curve.GetEndPoint(0);
                    XYZ p2 = locCurve.Curve.GetEndPoint(1);

                    SetParam(wall, "ElementID", wall.Id.ToString());
                    SetParam(wall, "Position_X1", p1.X.ToString());
                    SetParam(wall, "Position_Y1", p1.Y.ToString());
                    SetParam(wall, "Position_Z1", p1.Z.ToString());
                    SetParam(wall, "Position_X2", p2.X.ToString());
                    SetParam(wall, "Position_Y2", p2.Y.ToString());
                    SetParam(wall, "Position_Z2", p2.Z.ToString());

                    updatedCount++;
                }

                t2.Commit();
            }

            TaskDialog.Show("Bai 5 - Hoan thanh",
                $"Đã tạo 7 trường dữ liệu Text và ghi tọa độ thành công cho {updatedCount} bức tường!\n" +
                "Click chọn bất kỳ bức tường nào rồi kiểm tra mục Text ở bảng Properties.");

            return Result.Succeeded;
        }

        private void BindWallParameters(UIApplication app, DefinitionFile defFile)
        {
            Document doc = app.ActiveUIDocument.Document;
            DefinitionGroups groups = defFile.Groups;
            DefinitionGroup group = groups.get_Item("Revit API Course 04") ?? groups.Create("Revit API Course 04");

            CategorySet catSet = app.Application.Create.NewCategorySet();
            Category wallCat = Category.GetCategory(doc, BuiltInCategory.OST_Walls);
            catSet.Insert(wallCat);

            InstanceBinding binding = app.Application.Create.NewInstanceBinding(catSet);
            BindingMap bindingMap = doc.ParameterBindings;

            foreach (string paramName in ParamNames)
            {
                Definition def = group.Definitions.get_Item(paramName);
                if (def == null)
                {
#if REVIT_2021_OR_OLDER
                    var options = new ExternalDefinitionCreationOptions(paramName, ParameterType.Text);
#else
                    var options = new ExternalDefinitionCreationOptions(paramName, SpecTypeId.String.Text);
#endif
                    def = group.Definitions.Create(options);
                }

                if (!bindingMap.Contains(def))
                {
#if REVIT_2025_OR_NEWER
                    bindingMap.Insert(def, binding, GroupTypeId.Text);
#else
                    bindingMap.Insert(def, binding, BuiltInParameterGroup.PG_TEXT);
#endif
                }
            }
        }

        private void SetParam(Element elem, string paramName, string value)
        {
            Parameter p = elem.LookupParameter(paramName);
            if (p != null && !p.IsReadOnly)
            {
                p.Set(value);
            }
        }
    }
}
