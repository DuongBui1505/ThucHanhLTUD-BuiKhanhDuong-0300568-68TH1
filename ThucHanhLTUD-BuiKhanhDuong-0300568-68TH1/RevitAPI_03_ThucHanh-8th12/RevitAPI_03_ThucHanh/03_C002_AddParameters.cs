using System;
using System.IO;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitAPI_03_ThucHanh
{
    /// <summary>
    /// Slide 14-18 (C002_AddParameters): Thêm mới Shared Instance Parameter "Note" (kiểu Text) vào nhóm Text cho đối tượng Walls.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class C002_AddParameters : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            string sharedParamPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "RevitAPI_ShareParameter_Note.txt");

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
                    message = "Không thể mở file Shared Parameter.";
                    return Result.Failed;
                }

                bool bindResult;
                using (Transaction trans = new Transaction(doc, "Instance Binding - Note"))
                {
                    trans.Start();
                    bindResult = SetNewParameterToWall(uidoc.Application, defFile, "Revit API Course", "Note");
                    trans.Commit();
                }

                if (bindResult)
                {
                    TaskDialog.Show("C002 - Add Parameters",
                        "Successfully add the new parameter \"Note\" by instance binding!");
                }
                else
                {
                    TaskDialog.Show("C002 - Add Parameters",
                        "Parameter \"Note\" đã tồn tại hoặc đã được gắn cho Walls trước đó.");
                }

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

        private bool SetNewParameterToWall(UIApplication app, DefinitionFile defFile, string groupName, string paramName)
        {
            DefinitionGroups myGroups = defFile.Groups;
            DefinitionGroup myGroup = myGroups.get_Item(groupName) ?? myGroups.Create(groupName);

            Definition myDefinition = myGroup.Definitions.get_Item(paramName);
            if (myDefinition == null)
            {
#if REVIT2022_OR_GREATER
                ExternalDefinitionCreationOptions option =
                    new ExternalDefinitionCreationOptions(paramName, SpecTypeId.String.Text);
#else
                ExternalDefinitionCreationOptions option =
                    new ExternalDefinitionCreationOptions(paramName, ParameterType.Text);
#endif
                myDefinition = myGroup.Definitions.Create(option);
            }

            CategorySet myCategories = app.Application.Create.NewCategorySet();
            Category wallCategory = Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_Walls);
            myCategories.Insert(wallCategory);

            InstanceBinding instanceBinding = app.Application.Create.NewInstanceBinding(myCategories);
            BindingMap bindingMap = app.ActiveUIDocument.Document.ParameterBindings;

#if REVIT2024_OR_GREATER
            return bindingMap.Insert(myDefinition, instanceBinding, GroupTypeId.Text);
#else
            return bindingMap.Insert(myDefinition, instanceBinding, BuiltInParameterGroup.PG_TEXT);
#endif
        }
    }
}
