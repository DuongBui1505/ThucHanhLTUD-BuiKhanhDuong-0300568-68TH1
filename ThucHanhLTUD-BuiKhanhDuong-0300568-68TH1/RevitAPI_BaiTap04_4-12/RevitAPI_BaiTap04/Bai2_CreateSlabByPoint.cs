using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace CreateSlabByPoint
{
    [Transaction(TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            // Tim Level: uu tien "2F" (theo slide), sau do "Level 2" (trong BIM_MODEL_01_Small), roi toi Level cua View hien tai
            IList<Level> allLevels = new FilteredElementCollector(doc)
                .OfClass(typeof(Level))
                .Cast<Level>()
                .ToList();

            Level level = allLevels.FirstOrDefault(e => e.Name.Equals("2F", StringComparison.OrdinalIgnoreCase))
                       ?? allLevels.FirstOrDefault(e => e.Name.Equals("Level 2", StringComparison.OrdinalIgnoreCase))
                       ?? uidoc.ActiveView.GenLevel
                       ?? allLevels.FirstOrDefault();

            if (level == null)
            {
                TaskDialog.Show("Bai 2 - Loi", "Không tìm thấy Level nào trong dự án.");
                return Result.Failed;
            }

            // Dam bao View hien tai (ke ca 3D View) co Work Plane de PickPoint khong bi loi
            if (uidoc.ActiveView.SketchPlane == null)
            {
                using (Transaction spTx = new Transaction(doc, "Set SketchPlane"))
                {
                    spTx.Start();
                    Plane plane = Plane.CreateByNormalAndOrigin(XYZ.BasisZ, new XYZ(0, 0, level.Elevation));
                    uidoc.ActiveView.SketchPlane = SketchPlane.Create(doc, plane);
                    spTx.Commit();
                }
            }

            XYZ raw1, raw2, raw3, raw4;
            try
            {
                raw1 = uidoc.Selection.PickPoint("Click điểm thứ 1 của sàn (theo vòng khép kín)");
                raw2 = uidoc.Selection.PickPoint("Click điểm thứ 2 của sàn");
                raw3 = uidoc.Selection.PickPoint("Click điểm thứ 3 của sàn");
                raw4 = uidoc.Selection.PickPoint("Click điểm thứ 4 của sàn");
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }

            // Dua 4 diem ve cung cao do cua Level de dam bao mat phang khep kin
            double z = level.Elevation;
            XYZ point1 = new XYZ(raw1.X, raw1.Y, z);
            XYZ point2 = new XYZ(raw2.X, raw2.Y, z);
            XYZ point3 = new XYZ(raw3.X, raw3.Y, z);
            XYZ point4 = new XYZ(raw4.X, raw4.Y, z);

            try
            {
                Line line1 = Line.CreateBound(point1, point2);
                Line line2 = Line.CreateBound(point2, point3);
                Line line3 = Line.CreateBound(point3, point4);
                Line line4 = Line.CreateBound(point4, point1);

                using (Transaction tx = new Transaction(doc, "Create Sloped Slab"))
                {
                    tx.Start();

#if REVIT_2021_OR_OLDER
                    CurveArray curveArray = new CurveArray();
                    curveArray.Append(line1);
                    curveArray.Append(line2);
                    curveArray.Append(line3);
                    curveArray.Append(line4);

                    Floor floor = doc.Create.NewSlab(curveArray, level, curveArray.get_Item(1) as Line, 0, true);
#else
                    CurveLoop curveLoop = new CurveLoop();
                    curveLoop.Append(line1);
                    curveLoop.Append(line2);
                    curveLoop.Append(line3);
                    curveLoop.Append(line4);

                    ElementId floorTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.FloorType);
                    if (floorTypeId == ElementId.InvalidElementId)
                    {
                        floorTypeId = new FilteredElementCollector(doc)
                            .OfClass(typeof(FloorType))
                            .FirstElementId();
                    }

                    Floor floor = Floor.Create(
                        doc,
                        new List<CurveLoop> { curveLoop },
                        floorTypeId,
                        level.Id,
                        true,
                        null,
                        0.0
                    );
#endif
                    tx.Commit();

                    TaskDialog.Show("Bai 2 - Thanh cong", $"Đã tạo sàn thành công tại {level.Name} (ID: {floor.Id}).");
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Bai 2 - Loi tao san",
                    "Không thể tạo sàn từ 4 điểm vừa chọn (hãy click 4 điểm theo đúng thứ tự vòng tròn, không cắt chéo nhau).\n\nChi tiết: " + ex.Message);
                return Result.Failed;
            }
        }
    }
}
