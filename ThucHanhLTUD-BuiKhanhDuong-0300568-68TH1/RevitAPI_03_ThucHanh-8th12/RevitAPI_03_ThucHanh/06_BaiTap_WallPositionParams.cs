using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_03_ThucHanh
{
    /// <summary>
    /// BÀI TẬP THỰC HÀNH THEO HÌNH ẢNH:
    /// 1. Tạo thêm 7 trường dữ liệu Shared Instance Parameter (kiểu Text, nằm trong nhóm Text) cho đối tượng Walls:
    ///    - ElementID
    ///    - Position_X1, Position_Y1, Position_Z1 (tọa độ điểm đầu của tường)
    ///    - Position_X2, Position_Y2, Position_Z2 (tọa độ điểm cuối của tường)
    /// 2. Tự động đọc ID và tọa độ 2 đầu (LocationCurve) của các Walls đang chọn (hoặc toàn bộ Walls nếu chưa chọn gì)
    ///    rồi ghi giá trị vào 7 trường dữ liệu trên.
    /// 3. Đồng thời xuất bảng thống kê kết quả ra file Wall_Position_Export.txt.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class BaiTap_WallPositionParams : IExternalCommand
    {
        private static readonly string[] ParameterNames =
        {
            "ElementID",
            "Position_X1",
            "Position_Y1",
            "Position_Z1",
            "Position_X2",
            "Position_Y2",
            "Position_Z2"
        };

        private const string SharedParamGroupName = "Revit API Wall Position";

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            List<Wall> targetWalls = GetTargetWalls(uidoc, doc);
            if (targetWalls.Count == 0)
            {
                TaskDialog.Show("Wall Position Parameters", "Không tìm thấy đối tượng Wall nào để xử lý.");
                return Result.Cancelled;
            }

            string baseFolder = !string.IsNullOrEmpty(doc.PathName)
                ? Path.GetDirectoryName(doc.PathName)
                : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            string sharedParamPath = Path.Combine(baseFolder, "WallPosition_SharedParameters.txt");
            string originalSharedParamFile = doc.Application.SharedParametersFilename;

            try
            {
                if (!File.Exists(sharedParamPath))
                {
                    using (FileStream fs = File.Create(sharedParamPath)) { }
                }

                doc.Application.SharedParametersFilename = sharedParamPath;
                DefinitionFile defFile = doc.Application.OpenSharedParameterFile();

                if (defFile == null)
                {
                    message = "Không thể mở hoặc tạo file Shared Parameter.";
                    return Result.Failed;
                }

                int createdCount = 0;
                int updatedWalls = 0;
                StringBuilder exportLines = new StringBuilder();
                exportLines.AppendLine("ElementID\tPosition_X1\tPosition_Y1\tPosition_Z1\tPosition_X2\tPosition_Y2\tPosition_Z2");

                using (TransactionGroup tg = new TransactionGroup(doc, "Tạo và ghi thông tin vị trí cho Walls"))
                {
                    tg.Start();

                    // TRANSACTION 1: TẠO 7 SHARED PARAMETERS KIỂU TEXT CHO WALLS
                    using (Transaction t1 = new Transaction(doc, "Create Wall Position Shared Parameters"))
                    {
                        t1.Start();
                        createdCount = EnsureWallTextParameters(uidoc.Application, doc, defFile);
                        t1.Commit();
                    }

                    // TRANSACTION 2: GHI ELEMENTID VÀ TỌA ĐỘ 2 ĐẦU TƯỜNG
                    using (Transaction t2 = new Transaction(doc, "Populate Wall ElementID and Coordinates"))
                    {
                        t2.Start();

                        foreach (Wall wall in targetWalls)
                        {
                            LocationCurve locCurve = wall.Location as LocationCurve;
                            if (locCurve == null || locCurve.Curve == null || !locCurve.Curve.IsBound)
                                continue;

                            Curve curve = locCurve.Curve;
                            XYZ p1 = curve.GetEndPoint(0);
                            XYZ p2 = curve.GetEndPoint(1);

                            string idStr = wall.Id.ToString();
                            string x1 = p1.X.ToString(CultureInfo.InvariantCulture);
                            string y1 = p1.Y.ToString(CultureInfo.InvariantCulture);
                            string z1 = p1.Z.ToString(CultureInfo.InvariantCulture);
                            string x2 = p2.X.ToString(CultureInfo.InvariantCulture);
                            string y2 = p2.Y.ToString(CultureInfo.InvariantCulture);
                            string z2 = p2.Z.ToString(CultureInfo.InvariantCulture);

                            SetTextParameter(wall, "ElementID", idStr);
                            SetTextParameter(wall, "Position_X1", x1);
                            SetTextParameter(wall, "Position_Y1", y1);
                            SetTextParameter(wall, "Position_Z1", z1);
                            SetTextParameter(wall, "Position_X2", x2);
                            SetTextParameter(wall, "Position_Y2", y2);
                            SetTextParameter(wall, "Position_Z2", z2);

                            exportLines.AppendLine($"{idStr}\t{x1}\t{y1}\t{z1}\t{x2}\t{y2}\t{z2}");
                            updatedWalls++;
                        }

                        t2.Commit();
                    }

                    tg.Assimilate();
                }

                string exportPath = Path.Combine(baseFolder, "Wall_Position_Export.txt");
                File.WriteAllText(exportPath, exportLines.ToString(), Encoding.UTF8);

                TaskDialog.Show(
                    "Hoàn thành - Wall Position Parameters",
                    $"• Số trường dữ liệu Text mới tạo: {createdCount}/7\n" +
                    $"• Số đối tượng Wall đã ghi dữ liệu: {updatedWalls}/{targetWalls.Count}\n" +
                    $"• File Shared Parameter: {sharedParamPath}\n" +
                    $"• File xuất dữ liệu: {exportPath}\n\n" +
                    "Hãy chọn 1 bức tường và kiểm tra mục Text trong bảng Properties.");

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
            finally
            {
                if (!string.IsNullOrEmpty(originalSharedParamFile) && File.Exists(originalSharedParamFile))
                {
                    doc.Application.SharedParametersFilename = originalSharedParamFile;
                }
            }
        }

        private List<Wall> GetTargetWalls(UIDocument uidoc, Document doc)
        {
            ICollection<ElementId> selectedIds = uidoc.Selection.GetElementIds();
            if (selectedIds != null && selectedIds.Count > 0)
            {
                List<Wall> selectedWalls = selectedIds
                    .Select(id => doc.GetElement(id) as Wall)
                    .Where(w => w != null)
                    .ToList();

                if (selectedWalls.Count > 0)
                    return selectedWalls;
            }

            return new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_Walls)
                .WhereElementIsNotElementType()
                .OfClass(typeof(Wall))
                .Cast<Wall>()
                .ToList();
        }

        private int EnsureWallTextParameters(UIApplication app, Document doc, DefinitionFile defFile)
        {
            DefinitionGroups groups = defFile.Groups;
            DefinitionGroup group = groups.get_Item(SharedParamGroupName) ?? groups.Create(SharedParamGroupName);

            Category wallCat = Category.GetCategory(doc, BuiltInCategory.OST_Walls);
            BindingMap bindingMap = doc.ParameterBindings;
            int newlyBoundCount = 0;

            foreach (string paramName in ParameterNames)
            {
                Definition definition = group.Definitions.get_Item(paramName);
                if (definition == null)
                {
#if REVIT2022_OR_GREATER
                    ExternalDefinitionCreationOptions options =
                        new ExternalDefinitionCreationOptions(paramName, SpecTypeId.String.Text);
#else
                    ExternalDefinitionCreationOptions options =
                        new ExternalDefinitionCreationOptions(paramName, ParameterType.Text);
#endif
                    definition = group.Definitions.Create(options);
                }

                if (IsParameterBoundToCategory(bindingMap, paramName, wallCat))
                {
                    continue;
                }

                CategorySet catSet = app.Application.Create.NewCategorySet();
                catSet.Insert(wallCat);
                InstanceBinding binding = app.Application.Create.NewInstanceBinding(catSet);

#if REVIT2024_OR_GREATER
                bool inserted = bindingMap.Insert(definition, binding, GroupTypeId.Text);
#else
                bool inserted = bindingMap.Insert(definition, binding, BuiltInParameterGroup.PG_TEXT);
#endif
                if (inserted)
                {
                    newlyBoundCount++;
                }
            }

            return newlyBoundCount;
        }

        private bool IsParameterBoundToCategory(BindingMap bindingMap, string paramName, Category targetCat)
        {
            DefinitionBindingMapIterator it = bindingMap.ForwardIterator();
            it.Reset();
            while (it.MoveNext())
            {
                Definition def = it.Key;
                if (def != null && string.Equals(def.Name, paramName, StringComparison.OrdinalIgnoreCase))
                {
                    if (it.Current is ElementBinding eb && eb.Categories != null && eb.Categories.Contains(targetCat))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private void SetTextParameter(Element elem, string paramName, string value)
        {
            Parameter p = elem.LookupParameter(paramName);

            if (p == null)
            {
                foreach (Parameter candidate in elem.Parameters)
                {
                    if (candidate.Definition != null &&
                        string.Equals(candidate.Definition.Name, paramName, StringComparison.OrdinalIgnoreCase))
                    {
                        p = candidate;
                        break;
                    }
                }
            }

            if (p != null && !p.IsReadOnly && p.StorageType == StorageType.String)
            {
                p.Set(value);
            }
        }
    }
}
