using MothercareImportData.Models;
using MothercareImportData.Utils;
using NPOI.Util;
using NSAX.Helpers;
using Org.BouncyCastle.Asn1.Cms;
using SixLabors.Fonts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MothercareImportData.Services
{
    internal class ExcelFileService
    {
        public static List<T> GetExcelData<T>(List<LiRow> rows, int firstLineInUse) where T : new()
        {
            var i = firstLineInUse;
            var result = new List<T>();
            if (typeof(T) == typeof(ItemMasterRecord))
            {
                // Handle ItemMasterRecord specific logic here
                foreach (var row in rows)
                {
                    var item = new ItemMasterRecord();
                    // Map row data to item properties here
                    if (row.Columns.Any())
                    {
                        item.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "").Trim() : "";
                        item.Name = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "").Trim() : "";
                        item.TaxCode = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "").Trim() : "";
                        item.AssortmentDescription = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? row.Columns[3] : "").Trim() : "";
                        item.SupplierCode = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? row.Columns[4] : "").Trim() : "";
                        item.EnglishDescription = FileUtil.InBounds(5, row.Columns) ? (row.Columns.Count > 5 ? row.Columns[5] : "") : "";
                        item.Comments = FileUtil.InBounds(6, row.Columns) ? (row.Columns.Count > 6 ? row.Columns[6] : ""): "";
                        item.UnitOfMeasure = Convert.ToInt32(FileUtil.InBounds(7, row.Columns) ? (row.Columns.Count > 7 ? (row.Columns[7] != "" ? row.Columns[7] : "0") : "0") : "0");
                        //FileUtil.InBounds(7, row.Columns) ? (row.Columns.Count > 7 ? row.Columns[7] : "") : "";
                        item.PackageQuantity = Convert.ToDouble(FileUtil.InBounds(8, row.Columns) ? (row.Columns.Count > 8 ? (row.Columns[8] != "" ? row.Columns[8] : "0.0") : "0.0") : "0.0");
                        item.ComposedOfQuantity = Convert.ToInt32(FileUtil.InBounds(9, row.Columns) ? (row.Columns.Count > 9 ? (row.Columns[9] != "" ? row.Columns[9] : "0") : "0") : "0");
                        item.Division = FileUtil.InBounds(10, row.Columns) ? (row.Columns.Count > 10 ? row.Columns[10] : "").Trim() : "";
                        //Convert.ToInt32(FileUtil.InBounds(10, row.Columns) ? (row.Columns.Count > 10 ? (row.Columns[10] != "" ? row.Columns[10] : "0") : "0") : "0");
                        item.Department = FileUtil.InBounds(11, row.Columns) ? (row.Columns.Count > 11 ? row.Columns[11] : "").Trim() : "";
                        //Convert.ToInt32(FileUtil.InBounds(11, row.Columns) ? (row.Columns.Count > 11 ? (row.Columns[11] != "" ? row.Columns[11] : "0") : "0") : "0");
                        item.Subdept = FileUtil.InBounds(12, row.Columns) ? (row.Columns.Count > 12 ? row.Columns[12] : "").Trim() : "";
                        item.Class = FileUtil.InBounds(13, row.Columns) ? (row.Columns.Count > 13 ? row.Columns[13] : "").Trim() : "";
                        item.Year = Convert.ToInt32(FileUtil.InBounds(14, row.Columns) ? (row.Columns.Count > 14 ? (row.Columns[14] != "" ? row.Columns[14] : "0") : "0") : "0");
                        item.Season = Convert.ToInt32(FileUtil.InBounds(15, row.Columns) ? (row.Columns.Count > 15 ? (row.Columns[15] != "" ? row.Columns[15] : "0") : "0") : "0");
                        item.StatisticalYear = Convert.ToInt32(FileUtil.InBounds(16, row.Columns) ? (row.Columns.Count > 16 ? (row.Columns[16] != "" ? row.Columns[16] : "0") : "0") : "0");
                        item.StyleNo = FileUtil.InBounds(17, row.Columns) ? (row.Columns.Count > 17 ? row.Columns[17] : "").Trim() : "";
                        item.SizeGuide = FileUtil.InBounds(18, row.Columns) ? (row.Columns.Count > 18 ? row.Columns[18] : "").Trim() : "";
                        //Convert.ToInt32(FileUtil.InBounds(18, row.Columns) ? (row.Columns.Count > 18 ? (row.Columns[18] != "" ? row.Columns[18] : "0") : "0") : "0");
                        item.Size = FileUtil.InBounds(19, row.Columns) ? (row.Columns.Count > 19 ? row.Columns[19] : "").Trim() : "";
                        item.Color = FileUtil.InBounds(20, row.Columns) ? (row.Columns.Count > 20 ? row.Columns[20] : "").Trim() : "";
                        item.House = FileUtil.InBounds(21, row.Columns) ? (row.Columns.Count > 21 ? row.Columns[21] : "").Trim() : "";
                        //Convert.ToInt32(FileUtil.InBounds(21, row.Columns) ? (row.Columns.Count > 21 ? (row.Columns[21] != "" ? row.Columns[21] : "0") : "0") : "0");
                        item.Brand = FileUtil.InBounds(22, row.Columns) ? (row.Columns.Count > 22 ? row.Columns[22] : "").Trim() : "";
                        //Convert.ToInt32(FileUtil.InBounds(22, row.Columns) ? (row.Columns.Count > 22 ? (row.Columns[22] != "" ? row.Columns[22] : "0") : "0") : "0");
                        item.VatCategory = Convert.ToInt32(FileUtil.InBounds(23, row.Columns) ? (row.Columns.Count > 23 ? (row.Columns[23] != "" ? row.Columns[23] : "0") : "0") : "0");
                        item.Phase = Convert.ToInt32(FileUtil.InBounds(24, row.Columns) ? (row.Columns.Count > 24 ? (row.Columns[24] != "" ? row.Columns[24] : "0") : "0") : "0");
                        item.Seasonality = FileUtil.InBounds(25, row.Columns) ? (row.Columns.Count > 25 ? row.Columns[25] : "").Trim() : "";
                        //Convert.ToInt32(FileUtil.InBounds(25, row.Columns) ? (row.Columns.Count > 25 ? (row.Columns[25] != "" ? row.Columns[25] : "0") : "0") : "0");
                        item.ListUp = Convert.ToInt32(FileUtil.InBounds(26, row.Columns) ? (row.Columns.Count > 26 ? (row.Columns[26] != "" ? row.Columns[26] : "0") : "0") : "0");
                        item.Outlet = Convert.ToDateTime(FileUtil.InBounds(27, row.Columns) ? (row.Columns.Count > 27 ? row.Columns[27] != "" ? DateTime.Parse(row.Columns[27]) : (DateTime?)null : (DateTime?)null) : (DateTime?)null);
                        item.NetWeight = Convert.ToDouble(FileUtil.InBounds(28, row.Columns) ? (row.Columns.Count > 28 ? (row.Columns[28] != "" ? row.Columns[28] : "0.0") : "0.0") : "0.0");
                        item.CountryOfOrigin = FileUtil.InBounds(29, row.Columns) ? (row.Columns.Count > 29 ? row.Columns[29] : "").Trim() : "";
                        item.Intrastat = FileUtil.InBounds(30, row.Columns) ? (row.Columns.Count > 30 ? row.Columns[30] : "").Trim() : "";
                        item.Status = Convert.ToInt32(FileUtil.InBounds(31, row.Columns) ? (row.Columns.Count > 31 ? (row.Columns[31] != "" ? row.Columns[31] : "0") : "0") : "0");
                        item.Collection = FileUtil.InBounds(32, row.Columns) ? (row.Columns.Count > 32 ? row.Columns[32] : "").Trim() : "";
                        item.CommercialCollection = FileUtil.InBounds(33, row.Columns) ? (row.Columns.Count > 33 ? row.Columns[33] : "").Trim() : "";
                        item.Bu = FileUtil.InBounds(34, row.Columns) ? (row.Columns.Count > 34 ? row.Columns[34] : "").Trim() : "";
                        item.ItemType = FileUtil.InBounds(35, row.Columns) ? (row.Columns.Count > 35 ? row.Columns[35] : "").Trim() : "";
                        //Convert.ToInt32(FileUtil.InBounds(35, row.Columns) ? (row.Columns.Count > 35 ? (row.Columns[35] != "" ? row.Columns[35] : "0") : "0") : "0");
                        //item.AccountingType = FileUtil.InBounds(36, row.Columns) ? (row.Columns.Count > 36 ? row.Columns[36] : "") : "";
                        //item.ImagePath = FileUtil.InBounds(37, row.Columns) ? (row.Columns.Count > 37 ? row.Columns[37] : "") : "";
                        item.RestockWithPackage = Convert.ToInt32(FileUtil.InBounds(36, row.Columns) ? (row.Columns.Count > 36 ? (row.Columns[36] != "" ? row.Columns[36] : "0") : "0") : "0");
                        item.WarrantyMonths = Convert.ToInt32(FileUtil.InBounds(37, row.Columns) ? (row.Columns.Count > 37 ? (row.Columns[37] != "" ? row.Columns[37] : "0") : "0") : "0");
                        item.EshopMasterCode = FileUtil.InBounds(38, row.Columns) ? (row.Columns.Count > 38 ? row.Columns[38] : "").Trim() : "";
                        item.Height = Convert.ToDouble(FileUtil.InBounds(39, row.Columns) ? (row.Columns.Count > 39 ? (row.Columns[39] != "" ? row.Columns[39] : "0.0") : "0.0") : "0.0");
                        item.Length = Convert.ToDouble(FileUtil.InBounds(40, row.Columns) ? (row.Columns.Count > 40 ? (row.Columns[40] != "" ? row.Columns[40] : "0.0") : "0.0") : "0.0");
                        item.Width = Convert.ToDouble(FileUtil.InBounds(41, row.Columns) ? (row.Columns.Count > 41 ? (row.Columns[41] != "" ? row.Columns[41] : "0.0") : "0.0") : "0.0");
                        item.ItemCubeM = Convert.ToDouble(FileUtil.InBounds(42, row.Columns) ? (row.Columns.Count > 42 ? (row.Columns[42] != "" ? row.Columns[42] : "0.0") : "0.0") : "0.0");
                        item.PhotoName = FileUtil.InBounds(43, row.Columns) ? (row.Columns.Count > 43 ? row.Columns[43] : "").Trim() : "";
                        item.ExtendedCollection = Convert.ToInt32(FileUtil.InBounds(44, row.Columns) ? (row.Columns.Count > 44 ? (row.Columns[44] !="" ? row.Columns[44] : "0") : "0") : "0");
                        item.WorkInProgressInGr = Convert.ToInt32(FileUtil.InBounds(45, row.Columns) ? (row.Columns.Count > 45 ? row.Columns[45] : "0") : "0");
                        item.ToBePublishedInGr = Convert.ToInt32(FileUtil.InBounds(46, row.Columns) ? (row.Columns.Count > 46 ? row.Columns[46] : "0") : "0");
                        //item.ToBeUnpublishedInGr = Convert.ToInt32(FileUtil.InBounds(47, row.Columns) ? (row.Columns.Count > 47 ? row.Columns[47] : "0") : "0");
                        item.HasTranslation = Convert.ToInt32(FileUtil.InBounds(47, row.Columns) ? (row.Columns.Count > 47 ? row.Columns[47] : "0") : "0");
                        item.IsPublishedInGr = Convert.ToInt32(FileUtil.InBounds(48, row.Columns) ? (row.Columns.Count > 48 ? row.Columns[48] : "0") : "0");
                        item.ToBePublishedInSkroutz = Convert.ToInt32(FileUtil.InBounds(49, row.Columns) ? (row.Columns.Count > 49 ? row.Columns[49] : "0") : "0");
                        item.ToBePublishedInPublic = Convert.ToInt32(FileUtil.InBounds(50, row.Columns) ? (row.Columns.Count > 50 ? row.Columns[50] : "0") : "0");
                        result.Add((T)(object)item);
                    }
                    i++;
                }
            }
            else if (typeof(T) == typeof(BarcodeRecord))
            {
                foreach (var row in rows)
                {
                    var barcode = new BarcodeRecord();
                    if (row.Columns.Any())
                    {
                        barcode.Barcode = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        barcode.ItemCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        barcode.ColorCode = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                        barcode.SizeCode = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? row.Columns[3] : "") : "";
                        result.Add((T)(object)barcode);
                    }
                    i++;
                }
            }
            else if (typeof(T) == typeof(DivisionRecord))
            {
                foreach (var row in rows)
                {
                    var division = new DivisionRecord();
                    if (row.Columns.Any())
                    {
                        division.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        division.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)division);
                    }
                    i++;
                }
            }
            else if (typeof(T) == typeof(DepartmentRecord))
            {
                foreach (var row in rows)
                {
                    var department = new DepartmentRecord();
                    if (row.Columns.Any())
                    {
                        department.Division = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        department.Code = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        department.Description = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                        result.Add((T)(object)department);
                    }
                    i++;
                }
            }
            else if (typeof(T) == typeof(SubdepartmentRecord))
            {
                foreach (var row in rows)
                {
                    var subdepartment = new SubdepartmentRecord();
                    if (row.Columns.Any())
                    {
                        subdepartment.Division = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        subdepartment.DepartmentCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        subdepartment.Code = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                        subdepartment.Description = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? row.Columns[3] : "") : "";
                        result.Add((T)(object)subdepartment);
                    }
                    i++;
                }

            }
            else if (typeof(T) == typeof(ClassRecord))
            {
                foreach (var row in rows)
                {
                    var classRecord = new ClassRecord();
                    if (row.Columns.Any())
                    {
                        classRecord.Division = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        classRecord.DepartmentCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        classRecord.SubdeptCode = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                        classRecord.Code = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? row.Columns[3] : "") : "";
                        classRecord.Description = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? row.Columns[4] : "") : "";
                        result.Add((T)(object)classRecord);
                    }
                }
            }
            else if (typeof(T) == typeof(BrandRecord))
            {
                foreach (var row in rows)
                {
                    var brand = new BrandRecord();
                    if (row.Columns.Any())
                    {
                        brand.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        brand.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)brand);
                    }
                }
            }
            else if (typeof(T) == typeof(CollectionRecord))
            {
                foreach (var row in rows)
                {
                    var collection = new CollectionRecord();
                    if (row.Columns.Any())
                    {
                        collection.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        collection.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)collection);
                    }
                }
            }
            else if (typeof(T) == typeof(CommercialCollectionRecord))
            {
                foreach (var row in rows)
                {
                    var collection = new CommercialCollectionRecord();
                    if (row.Columns.Any())
                    {
                        collection.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        collection.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)collection);
                    }
                }
            }
            else if (typeof(T) == typeof(BuRecord))
            {
                foreach (var row in rows)
                {
                    var bu = new BuRecord();
                    if (row.Columns.Any())
                    {
                        bu.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        bu.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)bu);
                    }
                }
            }
            else if (typeof(T) == typeof(ItemTypeRecord))
            {
                foreach (var row in rows)
                {
                    var itemType = new ItemTypeRecord();
                    if (row.Columns.Any())
                    {
                        itemType.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        itemType.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)itemType);
                    }
                }
            }
            else if (typeof(T) == typeof(StatusRecord))
            {
                foreach (var row in rows)
                {
                    var status = new StatusRecord();
                    if (row.Columns.Any())
                    {
                        status.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        status.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)status);
                    }
                }
            }
            else if (typeof(T) == typeof(AccountingTypeRecord))
            {
                foreach (var row in rows)
                {
                    var accountingType = new AccountingTypeRecord();
                    if (row.Columns.Any())
                    {
                        accountingType.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        accountingType.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)accountingType);
                    }

                }
            }
            else if (typeof(T) == typeof(SimilarItemRecord))
            {
                foreach (var row in rows)
                {
                    var similarItem = new SimilarItemRecord();
                    if (row.Columns.Any())
                    {
                        similarItem.ItemCode = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        similarItem.ReferenceItemCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)similarItem);
                    }
                }
            }
            else if (typeof(T) == typeof(AddOnRecord))
            {
                foreach (var row in rows)
                {
                    var addOn = new AddOnRecord();
                    if (row.Columns.Any())
                    {
                        addOn.AddonTypeCode = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        addOn.ItemCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        addOn.AddOnItemCode = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                        result.Add((T)(object)addOn);
                    }
                }
            }
            //else if (typeof(T) == typeof(AttributeRecord))
            //{
            //    foreach (var row in rows)
            //    {
            //        var attribute = new AttributeRecord();
            //        if (row.Columns.Any())
            //        {
            //            attribute.LanguageCode = Convert.ToInt32(FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "0") : "0");
            //            attribute.ItemCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
            //            attribute.Attribute0Code = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
            //            attribute.Attribute0Description = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? row.Columns[3] : "") : "";
            //            attribute.Attribute1Code = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? row.Columns[4] : "") : "";
            //            attribute.Attribute1Description = FileUtil.InBounds(5, row.Columns) ? (row.Columns.Count > 5 ? row.Columns[5] : "") : "";
            //            attribute.FreeText = FileUtil.InBounds(6, row.Columns) ? (row.Columns.Count > 6 ? row.Columns[6] : "") : "";
            //            result.Add((T)(object)attribute);
            //        }
            //    }
            //}
            //else if (typeof(T) == typeof(TagRecord))
            //{
            //    foreach (var row in rows)
            //    {
            //        var tag = new TagRecord();
            //        if (row.Columns.Any())
            //        {
            //            tag.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
            //            tag.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
            //            tag.ItemCode = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
            //            tag.DateFrom = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? (DateTime?)Convert.ToDateTime(row.Columns[3]) : null) : null;
            //            tag.DateTo = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? (DateTime?)Convert.ToDateTime(row.Columns[4]) : null) : null;
            //            tag.Active = FileUtil.InBounds(5, row.Columns) ? (row.Columns.Count > 5 ? Convert.ToBoolean(row.Columns[5]) : false) : false;
            //            result.Add((T)(object)tag);
            //        }
            //    }
            //}
            else if (typeof(T) == typeof(SizeRecord))
            {
                foreach (var row in rows)
                {
                    var size = new SizeRecord();
                    if (row.Columns.Any())
                    {
                        size.SizeGuideCode = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        size.Code = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        size.Description = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                        size.OrderByNo = Convert.ToInt32(FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? (row.Columns[3] != "" ? row.Columns[3] : "0") : "0") : "0");
                        size.Attribute29ValueCode = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? row.Columns[4] : "") : "";
                        size.Attribute51ValueCode = FileUtil.InBounds(5, row.Columns) ? (row.Columns.Count > 5 ? row.Columns[5] : "") : "";
                        result.Add((T)(object)size);
                    }
                }
            }
            else if (typeof(T) == typeof(SizeGuideRecord))
            {
                foreach (var row in rows)
                {
                    var sizeGuide = new SizeGuideRecord();
                    if (row.Columns.Any())
                    {
                        sizeGuide.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        sizeGuide.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)sizeGuide);
                    }
                }
            }
            else if (typeof(T) == typeof(SeasonalityRecord))
            {
                foreach (var row in rows)
                {
                    var seasonality = new SeasonalityRecord();
                    if (row.Columns.Any())
                    {
                        seasonality.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        seasonality.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)seasonality);
                    }
                }
            }
            else if (typeof(T) == typeof(HouseRecord))
            {
                foreach (var row in rows)
                {
                    var house = new HouseRecord();
                    if (row.Columns.Any())
                    {
                        house.Code = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        house.Description = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)house);
                    }
                }
            }
            else if (typeof(T) == typeof(SupBarcodeRecord))
            {
                foreach (var row in rows)
                {
                    var supBarcode = new SupBarcodeRecord();
                    if (row.Columns.Any())
                    {
                        supBarcode.TaxCode = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        supBarcode.SupBarcode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        result.Add((T)(object)supBarcode);
                    }
                }
            }
            else if (typeof(T) == typeof(Models.AttributeRecord))
            {
                List<AttributeRecord> attributes = new List<AttributeRecord>();
                foreach (var row in rows)
                {
                    var langCode = Convert.ToInt32(FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? (row.Columns[0] != "" ? row.Columns[0] : "0") : "0") : "0");
                    var attributeCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                    string attributeDescription = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                    var valueCode = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? row.Columns[3] : "") : "";
                    string valueDescription = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? row.Columns[4] : "") : "";
                    // Βρίσκουμε ή δημιουργούμε το Attribute
                    AttributeRecord attribute = attributes.FirstOrDefault(x => x.Code == attributeCode);
                    if (attribute == null)
                    {
                        attribute = new AttributeRecord
                        {
                            Code = attributeCode
                        };
                        attributes.Add(attribute);
                    }
                    // Προσθέτουμε τη μετάφραση του Attribute
                    if (!attribute.Translations.Any(x => x.LanguageCode == langCode))
                    {
                        attribute.Translations.Add(new AttributeTranslation
                        {
                            LanguageCode = langCode,
                            Description = attributeDescription
                        });
                    }
                    // Βρίσκουμε ή δημιουργούμε το Value
                    AttributeValue value = attribute.Values.FirstOrDefault(x => x.Code == valueCode);
                    if (value == null)
                    {
                        value = new AttributeValue
                        {
                            Code = valueCode
                        };

                        attribute.Values.Add(value);
                    }
                    // Προσθέτουμε τη μετάφραση του Value
                    if (!value.Translations.Any(x => x.LanguageCode == langCode))
                    {
                        value.Translations.Add(new AttributeValueTranslation
                        {
                            LanguageCode = langCode,
                            Description = valueDescription
                        });
                    }
                }
                result.AddRange((IEnumerable<T>)attributes);
                //Add((T)(object)attributes);
            }
            else if (typeof(T) == typeof(ProductAttributeRecord))
            {
                foreach (var row in rows)
                {
                    var productAttribute = new ProductAttributeRecord();
                    if (row.Columns.Any())
                    {
                        productAttribute.LanguageCode = Convert.ToInt32(FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? (row.Columns[0] != "" ? row.Columns[0] : "0") : "0") : "0");
                        productAttribute.ProductCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        productAttribute.AttributeCode = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                        productAttribute.AttributeValueCode = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? row.Columns[3] : "") : "";
                        productAttribute.FreeText = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? row.Columns[4] : "") : "";
                        result.Add((T)(object)productAttribute);
                    }
                }
            }
            else if (typeof(T) == typeof(ItemTextsRecord))
            {
                List<ItemTextsRecord> itemTexts = new List<ItemTextsRecord>();
                foreach (var row in rows)
                {
                    var langCode = Convert.ToInt32(FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? (row.Columns[0] != "" ? row.Columns[0] : "0") : "0") : "0");
                    var itemCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                    var labalTitle = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                    var labalDescription = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? row.Columns[3] : "") : "";
                    var eshopTitle = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? row.Columns[4] : "") : "";
                    var smallDescription = FileUtil.InBounds(5, row.Columns) ? (row.Columns.Count > 5 ? row.Columns[5] : "") : "";
                    var featureAndBenefits = FileUtil.InBounds(6, row.Columns) ? (row.Columns.Count > 6 ? row.Columns[6] : "") : "";
                    //var longDescription = FileUtil.InBounds(7, row.Columns) ? (row.Columns.Count > 7 ? row.Columns[7] : "") : "";
                    // Βρίσκουμε ή δημιουργούμε το κείμενο του προϊόντος
                    ItemTextsRecord itemText = itemTexts.FirstOrDefault(x => x.ItemCode == itemCode);
                    if (itemText == null)
                    {
                        itemText = new ItemTextsRecord
                        {
                            ItemCode = itemCode,
                            Texts = new List<TextsTranslation>()
                        };
                        itemTexts.Add(itemText);
                    }
                    // Προσθέτουμε τη μετάφραση του κείμενο του προϊόντος
                    if (!itemText.Texts.Any(x => x.LanguageCode == langCode))
                    {
                        itemText.Texts.Add(new TextsTranslation
                        {
                            LanguageCode = langCode,
                            LabelTitle = labalTitle,
                            LabelDescription = labalDescription,
                            EshopTitle = eshopTitle,
                            SmallDescription = smallDescription,
                            FeaturesAndBenefits = featureAndBenefits,
                            //LongDescription = longDescription
                        });
                    }
                }
                result.AddRange((IEnumerable<T>)itemTexts);
            }
            else if (typeof(T) == typeof(TagRecord))
            {
                List<TagRecord> tagRecords = new List<TagRecord>();
                foreach (var row in rows)
                {
                    var tagCode = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                    var tagDescription = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                    var itemCode = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                    var dateFrom = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? (DateTime?)Convert.ToDateTime(row.Columns[3]) : null) : null;
                    var dateTo = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? (DateTime?)Convert.ToDateTime(row.Columns[4]) : null) : null;
                    var isactive = Convert.ToInt32(FileUtil.InBounds(5, row.Columns) ? (row.Columns.Count > 5 ? (row.Columns[5] != "" ? row.Columns[5] : "0") : "0") : "0");
                    var active = isactive > 0 ? true : false;
                    // Βρίσκουμε ή δημιουργούμε το TagRecord
                    TagRecord tagRecord = tagRecords.FirstOrDefault(x => x.Code == tagCode);
                    if (tagRecord == null)
                    {
                        tagRecord = new TagRecord
                        {
                            Code = tagCode,
                            Description = tagDescription,
                            Items = new List<TagItems>(),
                            DateFrom = dateFrom,
                            DateTo = dateTo,
                            Active = active
                        };
                        tagRecords.Add(tagRecord);
                    }
                    // Προσθέτουμε το Item στον TagRecord
                    if (!tagRecord.Items.Any(x => x.ItemCode == itemCode))
                    {
                        tagRecord.Items.Add(new TagItems
                        {
                            ItemCode = itemCode
                        });
                    }
                }
                result.AddRange((IEnumerable<T>)tagRecords);
            }
            else if (typeof(T) == typeof(NidRecord))
            {
                List<NidRecord> nidRecords = new List<NidRecord>();
                foreach (var row in rows)
                {
                    var storeId = Convert.ToInt32(FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? (row.Columns[0] != "" ? row.Columns[0] : "0") : "0") : "0");
                    var itemCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                    var nid = Convert.ToInt32(FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? (row.Columns[2] != "" ? row.Columns[2] : "0") : "0") : "0");

                    DateTime? insdate = null;
                    if (FileUtil.InBounds(3, row.Columns) && row.Columns.Count > 3)
                    {
                        var value = row.Columns[3]?.ToString();

                        if (!string.IsNullOrWhiteSpace(value) &&
                            DateTime.TryParse(value, out DateTime parsedDate))
                        {
                            insdate = parsedDate;
                        }
                    }
                    // Βρίσκουμε ή δημιουργούμε το NidRecord
                    NidRecord nidRecord = nidRecords.FirstOrDefault(x => x.ItemCode == itemCode);
                    if (nidRecord == null)
                    {
                        nidRecord = new NidRecord
                        {
                            ItemCode = itemCode,
                            NidStores = new List<NidStores>()
                        };
                        nidRecords.Add(nidRecord);
                    }
                    // Προσθέτουμε το NidStores στον NidRecord
                    if (!nidRecord.NidStores.Any(x => x.StoreId == storeId))
                    {
                        nidRecord.NidStores.Add(new NidStores
                        {
                            StoreId = storeId,
                            Nid = nid,
                            InsDate = insdate ?? DateTime.MinValue
                        });
                    }
                }
                result.AddRange((IEnumerable<T>)nidRecords);
            }
            else if (typeof(T) == typeof(VatPerCountry))
            {
                List<VatPerCountry> vatPerCountries = new List<VatPerCountry>();
                foreach (var row in rows)
                {
                    var countryCode = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                    var fromDate = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? (DateTime?)Convert.ToDateTime(row.Columns[1]) : null) : null;
                    var division = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? row.Columns[2] : "") : "";
                    var department = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? row.Columns[3] : "") : "";
                    var subdepartment = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? row.Columns[4] : "") : "";
                    var classCode = FileUtil.InBounds(5, row.Columns) ? (row.Columns.Count > 5 ? row.Columns[5] : "") : "";
                    var style = FileUtil.InBounds(6, row.Columns) ? (row.Columns.Count > 6 ? row.Columns[6] : "") : "";
                    var perc = Convert.ToDouble(FileUtil.InBounds(7, row.Columns) ? (row.Columns.Count > 7 ? (row.Columns[7] != "" ? row.Columns[7] : "0.0") : "0.0") : "0.0");
                    // Δημιουργούμε το VatPerCountry
                    VatPerCountry vatPerCountry = new VatPerCountry
                    {
                        CountryCode = countryCode,
                        FromDate = fromDate ?? DateTime.MinValue,
                        Division = division,
                        Department = department,
                        Subdepartment = subdepartment,
                        Class = classCode,
                        Style = style,
                        Perc = perc
                    };
                    vatPerCountries.Add(vatPerCountry);
                }
                result.AddRange((IEnumerable<T>)vatPerCountries);
            }
            else if (typeof(T) == typeof(RecommendedForRecord))
            { 
                List<RecommendedForRecord> recommendedForRecords = new List<RecommendedForRecord>();
                foreach (var row in rows)
                {
                    var itemCode = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                    var attributeCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                    // Δημιουργούμε το RecommendedForRecord
                    RecommendedForRecord recommendedForRecord = new RecommendedForRecord
                    {
                        ItemCode = itemCode,
                        AttributeCode = attributeCode
                    };
                    recommendedForRecords.Add(recommendedForRecord);
                }
                result.AddRange((IEnumerable<T>)recommendedForRecords);
            }
            else if (typeof(T) == typeof(CategoriesData))
            {
                foreach (var row in rows)
                {
                    var category = new CategoriesData();
                    if (row.Columns.Any())
                    {
                        category.Ord1 = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? (row.Columns[0] != "" ? Convert.ToInt32(row.Columns[0]) : 0) : 0) : 0;
                        category.Ord2 = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? (row.Columns[1] != "" ? Convert.ToInt32(row.Columns[1]) : 0) : 0) : 0;
                        category.Ord3 = FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? (row.Columns[2] != "" ? Convert.ToInt32(row.Columns[2]) : 0) : 0) : 0;
                        category.Ord4 = FileUtil.InBounds(3, row.Columns) ? (row.Columns.Count > 3 ? (row.Columns[3] != "" ? Convert.ToInt32(row.Columns[3]) : 0) : 0) : 0;
                        category.Category1Code = FileUtil.InBounds(4, row.Columns) ? (row.Columns.Count > 4 ? row.Columns[4] : "") : "";
                        category.Category1Description = FileUtil.InBounds(5, row.Columns) ? (row.Columns.Count > 5 ? row.Columns[5] : "") : "";
                        category.Category1DescriptionEn = FileUtil.InBounds(6, row.Columns) ? (row.Columns.Count > 6 ? row.Columns[6] : "") : "";
                        category.Category2Code = FileUtil.InBounds(7, row.Columns) ? (row.Columns.Count > 7 ? row.Columns[7] : "") : "";
                        category.Category2Description = FileUtil.InBounds(8, row.Columns) ? (row.Columns.Count > 8 ? row.Columns[8] : "") : "";
                        category.Category2DescriptionEn = FileUtil.InBounds(9, row.Columns) ? (row.Columns.Count > 9 ? row.Columns[9] : "") : "";
                        category.Category3Code = FileUtil.InBounds(10, row.Columns) ? (row.Columns.Count > 10 ? row.Columns[10] : "") : "";
                        category.Category3Description = FileUtil.InBounds(11, row.Columns) ? (row.Columns.Count > 11 ? row.Columns[11] : "") : "";
                        category.Category3DescriptionEn = FileUtil.InBounds(12, row.Columns) ? (row.Columns.Count > 12 ? row.Columns[12] : "") : "";
                        category.Category4Code = FileUtil.InBounds(13, row.Columns) ? (row.Columns.Count > 13 ? row.Columns[13] : "") : "";
                        category.Category4Description = FileUtil.InBounds(14, row.Columns) ? (row.Columns.Count > 14 ? row.Columns[14] : "") : "";
                        category.Category4DescriptionEn = FileUtil.InBounds(15, row.Columns) ? (row.Columns.Count > 15 ? row.Columns[15] : "") : "";
                        result.Add((T)(object)category);
                    }
                }
            }
            else if (typeof(T) == typeof(CategoriesPerProduct))
            {
                foreach (var row in rows)
                {
                    var categoryPerProduct = new CategoriesPerProduct();
                    if (row.Columns.Any())
                    {
                        categoryPerProduct.ProductCode = FileUtil.InBounds(0, row.Columns) ? (row.Columns.Count > 0 ? row.Columns[0] : "") : "";
                        categoryPerProduct.CategoryCode = FileUtil.InBounds(1, row.Columns) ? (row.Columns.Count > 1 ? row.Columns[1] : "") : "";
                        categoryPerProduct.IsDefault = Convert.ToInt32(FileUtil.InBounds(2, row.Columns) ? (row.Columns.Count > 2 ? (row.Columns[2] != "" ? row.Columns[2] : "0") : "0") : "0");
                        result.Add((T)(object)categoryPerProduct);
                    }
                }
            }
            return result;
        }
    }
}
