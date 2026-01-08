using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.EnterpriseServices;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Security.AccessControl;
using System.Text;
using System.Web;

/// <summary>
/// Summary description for EnumHelper
/// </summary>
/// 

namespace Portal
{
    public static class EnumHelper
    {
        public static string ToRial(this int value)
        {
            return value.ToString("#,0 ریال");
        }
        public enum EnumPayStatus
        {
            [Display(Description = "Payed", Name = "Payed", ResourceType = typeof(Resources.Resource))]
            Payed = 0,
            [Display(Description = "NotChecked", Name = "NotChecked", ResourceType = typeof(Resources.Resource))]
            NotChecked = 1,
            [Display(Description = "DenyedRequest", Name = "DenyedRequest", ResourceType = typeof(Resources.Resource))]
            DenyedRequest = 2
        }

        public enum MenuType
        {
            [Display(Description = "ParentChildMenu", Name = "ParentChildMenu", ResourceType = typeof(Resources.Resource))]
            ParentChild = 0,
            [Display(Description = "MegaMenu", Name = "MegaMenu", ResourceType = typeof(Resources.Resource))]
            MegaMenu = 1//,
            //[Display(Description = "", Name = "", ResourceType = typeof(Resources.Resource))]
            //CenterLogo = 2
        }

        public enum EnumProductPriceChange
        {
            [Display(Description = "ProductPriceDecrease", Name = "ProductPriceDecrease", ResourceType = typeof(Resources.Resource))]
            Decrease = 0,
            [Display(Description = "ProductPriceIncrease", Name = "ProductPriceIncrease", ResourceType = typeof(Resources.Resource))]
            Increse = 1
            //[Display(Description = "ProductPrice", Name = "ProductPrice", ResourceType = typeof(Resources.Resource))]
            //ProductPrice = 2,
            //[Display(Description = "PropertyPrice", Name = "PropertyPrice", ResourceType = typeof(Resources.Resource))]
            //PropertyPrice = 3
        }

        public enum EnumTableType
        {
            Info = 1,
            GalleryImage = 2,
            Poll = 3,
            Link = 4,
            News = 5,
            Rss = 6,
            BlogPost = 7,
            staticModul = 8,
            ContactUsModul = 9,
            Product = 10,
            Category = 11,
            Newslater = 12,
            Form = 13,
            ConcertEvent = 14,
            ReletedKeyword = 15,
            Menu = 16,
            GalleryFilm = 17,
            BlogPostCategory = 18,
            Comments=19,
            Advertisment = 20,
            Ticket = 21,
            AllVisitOfSite =0,
            Hall=22,
            Concert=23,
            CounselingCenters=24,
        }
        public enum EnumCommentUse
        {
            [Display(Description = "News", Name = "News", ResourceType = typeof(Resources.Resource))]
            News = 5,
            [Display(Description = "BlogPosts", Name = "BlogPosts", ResourceType = typeof(Resources.Resource))]
            BlogPosts = 7,
            [Display(Description = "GalleryFilm", Name = "GalleryFilm", ResourceType = typeof(Resources.Resource))]
            GalleryFilm = 17,
            [Display(Description = "Product", Name = "Product", ResourceType = typeof(Resources.Resource))]
            Product = 10,
            [Display(Description = "CounselingCenters", Name = "CounselingCenters", ResourceType = typeof(Resources.Resource))]
            CounselingCenters = 24
        }
        public enum EnumFavoriteType
        {
            [Display(Description = "BlogPosts", Name = "BlogPosts", ResourceType = typeof(Resources.Resource))]
            BlogPosts = 7,
            [Display(Description = "Product", Name = "Product", ResourceType = typeof(Resources.Resource))]
            Product = 10
        }
        public enum EnumSenfType
        {
            [Display(Description = "News", Name = "News", ResourceType = typeof(Resources.Resource))]
            News = 5,
            [Display(Description = "Acticle", Name = "Acticle", ResourceType = typeof(Resources.Resource))]
            Acticle = 7,
            [Display(Description = "Shop", Name = "Shop", ResourceType = typeof(Resources.Resource))]
            Shop = 10
        }
        public enum EnumUserType
        {
            [Display(Description = "TypeByUser", Name = "TypeByUser", ResourceType = typeof(Resources.Resource))]
            ByUser = 1,
            [Display(Description = "Email", Name = "Email", ResourceType = typeof(Resources.Resource))]
            Email = 2,
            [Display(Description = "Mobile", Name = "Mobile", ResourceType = typeof(Resources.Resource))]
            Mobile = 3,
            //[Display(Description = "NationalCode", Name = "NationalCode", ResourceType = typeof(Resources.Resource))]
            //NationalCode = 4
        }
        public enum EnumSiteMapTables
        {
            [Display(Description = "Info", Name = "Info", ResourceType = typeof(Resources.Resource))]
            Info = 1,
            [Display(Description = "GalleryImage", Name = "GalleryImage", ResourceType = typeof(Resources.Resource))]
            GalleryImage = 2,
            [Display(Description = "News", Name = "News", ResourceType = typeof(Resources.Resource))]
            News = 5,
            [Display(Description = "BlogPost", Name = "BlogPost", ResourceType = typeof(Resources.Resource))]
            BlogPost = 7,
            [Display(Description = "Product", Name = "Product", ResourceType = typeof(Resources.Resource))]
            Product = 10,
            [Display(Description = "Category", Name = "Category", ResourceType = typeof(Resources.Resource))]
            Category = 11,
            [Display(Description = "Form", Name = "Form", ResourceType = typeof(Resources.Resource))]
            Form = 13,
            [Display(Description = "Menu", Name = "Menu", ResourceType = typeof(Resources.Resource))]
            Menu = 16,
            [Display(Description = "GalleryFilm", Name = "GalleryFilm", ResourceType = typeof(Resources.Resource))]
            GalleryFilm = 17,
            [Display(Description = "Advertisment", Name = "Advertisment", ResourceType = typeof(Resources.Resource))]
            Advertisment = 20,
            [Display(Description = "Ticket", Name = "Ticket", ResourceType = typeof(Resources.Resource))]
            Ticket = 21,
            [Display(Description = "Concert", Name = "Concert", ResourceType = typeof(Resources.Resource))]
            Concert = 23,
            [Display(Description = "CounselingCenters", Name = "CounselingCenters", ResourceType = typeof(Resources.Resource))]
            CounselingCenters = 24
        }
        public enum EnumRegisterField
        {
            [Display(Description = "UserNameType", Name = "UserNameType", ResourceType = typeof(Resources.Resource))]
            UserName = 1,
            [Display(Description = "PasswordType", Name = "PasswordType", ResourceType = typeof(Resources.Resource))]
            Password = 2,
            [Display(Description = "Name", Name = "Name", ResourceType = typeof(Resources.Resource))]
            FirstName = 3,
            [Display(Description = "LastName", Name = "LastName", ResourceType = typeof(Resources.Resource))]
            LastName = 4,
            [Display(Description = "Email", Name = "Email", ResourceType = typeof(Resources.Resource))]
            Email = 5,
            [Display(Description = "Mobile", Name = "Mobile", ResourceType = typeof(Resources.Resource))]
            MobileNumber = 6,
            [Display(Description = "Province", Name = "Province", ResourceType = typeof(Resources.Resource))]
            Province = 7,
            [Display(Description = "NationalCode", Name = "NationalCode", ResourceType = typeof(Resources.Resource))]
            NationalCode = 8,
            [Display(Description = "BrithDay", Name = "BrithDay", ResourceType = typeof(Resources.Resource))]
            BrithDay = 9,
            [Display(Description = "Adress", Name = "Adress", ResourceType = typeof(Resources.Resource))]
            Address = 10,
            [Display(Description = "Postalcode", Name = "Postalcode", ResourceType = typeof(Resources.Resource))]
            Postalcode = 11,
            [Display(Description = "Phonenumber", Name = "Phonenumber", ResourceType = typeof(Resources.Resource))]
            Phonenumber = 12,
            [Display(Description = "Description", Name = "Description", ResourceType = typeof(Resources.Resource))]
            Description = 13,
            [Display(Description = "Accountnumber", Name = "Accountnumber", ResourceType = typeof(Resources.Resource))]
            Accountnumber = 14,
            [Display(Description = "IntroductionMehthod", Name = "IntroductionMehthod", ResourceType = typeof(Resources.Resource))]
            IntroductionMehthod = 15,
            [Display(Description = "MembershipLevels", Name = "MembershipLevels", ResourceType = typeof(Resources.Resource))]
            MembershipLevels = 16,
            [Display(Description = "Captcha", Name = "Captcha", ResourceType = typeof(Resources.Resource))]
            Captcha = 17,
            [Display(Description = "Registrationcode", Name = "Registrationcode", ResourceType = typeof(Resources.Resource))]
            RegistrationCode = 18//,
            //[Display(Description = "TypeByUser", Name = "TypeByUser", ResourceType = typeof(Resources.Resource))]
            //NationalCode = 19,
            //[Display(Description = "TypeByUser", Name = "TypeByUser", ResourceType = typeof(Resources.Resource))]
            //NationalCode = 20,
        }
        public enum EnumPasswordType
        {
            [Display(Description = "TypeByUser", Name = "TypeByUser", ResourceType = typeof(Resources.Resource))]
            ByUser = 1,
            [Display(Description = "SendToEmail", Name = "SendToEmail", ResourceType = typeof(Resources.Resource))]
            Email = 2,
            [Display(Description = "SendToMobile", Name = "SendToMobile", ResourceType = typeof(Resources.Resource))]
            Mobile = 3
        }
        public enum EnumRegistrationLevel
        {
            [Display(Description = "PrimeryRegistration", Name = "PrimeryRegistration", ResourceType = typeof(Resources.Resource))]
            Primery = 1,
            [Display(Description = "SecondaryRegistration", Name = "SecondaryRegistration", ResourceType = typeof(Resources.Resource))]
            Secondary = 2
        }
        public enum CompanyOfCar
        {
            [Display( Name = "IranKhodro", ResourceType = typeof(Resources.Resource))]
            IranKhodro = 1,
            [Display( Name = "Saypa", ResourceType = typeof(Resources.Resource))]
            Saypa = 2,
            [Display( Name = "KermanMotor", ResourceType = typeof(Resources.Resource))]
            KermanMotor = 3,
            [Display( Name = "ModiranKhodro", ResourceType = typeof(Resources.Resource))]
            ModiranKhodro = 4,
            [Display( Name = "BahmanKhodro", ResourceType = typeof(Resources.Resource))]
            BahmanKhodro = 5,
            [Display( Name = "Other", ResourceType = typeof(Resources.Resource))]
            Other =6,


        }
        public enum TypeOfSokht
        {
            [Display( Name = "Benzin", ResourceType = typeof(Resources.Resource))]
            Benzin = 1,
            [Display( Name = "Gazoeil", ResourceType = typeof(Resources.Resource))]
            Gazoeil = 2,
            [Display( Name = "Dogane", ResourceType = typeof(Resources.Resource))]
            Dogane = 3,
            [Display( Name = "Barghi", ResourceType = typeof(Resources.Resource))]
            Barghi = 4,
            [Display( Name = "BenzinAndBargh", ResourceType = typeof(Resources.Resource))]
            BenzinAndBargh = 5,
           


        }
        public enum EnumTypeOfCar
        {
            [Display( Name = "Savari", ResourceType = typeof(Resources.Resource))]
            VanetNeysan = 1,
            [Display( Name = "VanetSystem", ResourceType = typeof(Resources.Resource))]
            VanetPeykan = 2,
            //[Display(Description = "VanetNeysan", Name = "VanetNeysan", ResourceType = typeof(Resources.Resource))]
            //VanetNeysan = 1,
            //[Display(Description = "VanetPeykan", Name = "VanetPeykan", ResourceType = typeof(Resources.Resource))]
            //VanetPeykan = 2,
            //[Display(Description = "VanetMazda", Name = "VanetMazda", ResourceType = typeof(Resources.Resource))]
            //VanetMazda = 3,
            //[Display(Description = "VanetPerayd", Name = "VanetPerayd", ResourceType = typeof(Resources.Resource))]
            //VanetPerayd = 4,
            //[Display(Description = "VanetArisan", Name = "VanetArisan", ResourceType = typeof(Resources.Resource))]
            //VanetArisan = 5,
            //[Display(Description = "VanetDatson", Name = "VanetDatson", ResourceType = typeof(Resources.Resource))]
            //VanetDatson = 6,
            //[Display(Description = "VanetToyota", Name = "VanetToyota", ResourceType = typeof(Resources.Resource))]
            //VanetToyota = 7,
            //[Display(Description = "VanetL90", Name = "VanetL90", ResourceType = typeof(Resources.Resource))]
            //VanetL90 = 8,
            //[Display(Description = "Vanetkara", Name = "Vanetkara", ResourceType = typeof(Resources.Resource))]
            //Vanetkara = 9,
            //[Display(Description = "Eisozo", Name = "Eisozo", ResourceType = typeof(Resources.Resource))]
            //Eisozo = 10,
            //[Display(Description = "VanetKapra", Name = "VanetKapra", ResourceType = typeof(Resources.Resource))]
            //VanetKapra = 11,
            //[Display(Description = "VanetPikap", Name = "VanetPikap", ResourceType = typeof(Resources.Resource))]
            //VanetPikap = 12,
            //[Display(Description = "Other", Name = "Other", ResourceType = typeof(Resources.Resource))]
            //Other = 13,

        }
        public enum EnumReservationField
        {
           
            [Display(Description = "Name", Name = "Name", ResourceType = typeof(Resources.Resource))]
            Name = 1,
            [Display(Description = "LastName", Name = "LastName", ResourceType = typeof(Resources.Resource))]
            LastName = 2,
            [Display(Description = "Email", Name = "Email", ResourceType = typeof(Resources.Resource))]
            Email = 3,
            [Display(Description = "Mobile", Name = "Mobile", ResourceType = typeof(Resources.Resource))]
            Mobile = 4,
            //[Display(Description = "Province", Name = "Province", ResourceType = typeof(Resources.Resource))]
            //Province = 5,
            [Display(Description = "NationalCode", Name = "NationalCode", ResourceType = typeof(Resources.Resource))]
            NationalCode = 6,
            //[Display(Description = "BrithDay", Name = "BrithDay", ResourceType = typeof(Resources.Resource))]
            //BrithDay =7,
            //[Display(Description = "Adress", Name = "Adress", ResourceType = typeof(Resources.Resource))]
            //Address = 8,
            //[Display(Description = "Postalcode", Name = "Postalcode", ResourceType = typeof(Resources.Resource))]
            //Postalcode = 9,
            //[Display(Description = "Phonenumber", Name = "Phonenumber", ResourceType = typeof(Resources.Resource))]
            //Phonenumber = 10,
            //[Display(Description = "Description", Name = "Description", ResourceType = typeof(Resources.Resource))]
            //Description = 11,
            //[Display(Description = "Accountnumber", Name = "Accountnumber", ResourceType = typeof(Resources.Resource))]
            //Accountnumber = 12,
            //[Display(Description = "Captcha", Name = "Captcha", ResourceType = typeof(Resources.Resource))]
            //Captcha = 13,
            [Display(Description = "Sex", Name = "Sex", ResourceType = typeof(Resources.Resource))]
            Sex = 14,
            [Display(Description = "EnglishName", Name = "EnglishName", ResourceType = typeof(Resources.Resource))]
            EnglishName = 15,
            [Display(Description = "EnglishFamily", Name = "EnglishFamily", ResourceType = typeof(Resources.Resource))]
            EnglishFamily = 16,
            [Display(Description = "CompanyName", Name = "CompanyName", ResourceType = typeof(Resources.Resource))]
            CompanyName = 17,
            [Display(Description = "EnglishCompanyName", Name = "EnglishCompanyName", ResourceType = typeof(Resources.Resource))]
            EnglishCompanyName = 18,
            [Display(Description = "PositionInTheCompany", Name = "PositionInTheCompany", ResourceType = typeof(Resources.Resource))]
            PositionInTheCompany = 19,
            [Display(Description = "CompanyAddress", Name = "CompanyAddress", ResourceType = typeof(Resources.Resource))]
            CompanyAddress = 20,
            [Display(Description = "CompanyPhone", Name = "CompanyPhone", ResourceType = typeof(Resources.Resource))]
            CompanyPhone = 21,
            [Display(Description = "Password", Name = "Password", ResourceType = typeof(Resources.Resource))]
            Password = 22,
            [Display(Description = "NameOfCar", Name = "NameOfCar", ResourceType = typeof(Resources.Resource))]
            NameOfCar = 23,
            [Display(Description = "ColorOfCar", Name = "ColorOfCar", ResourceType = typeof(Resources.Resource))]
            ColorOfCar = 24,
            [Display(Description = "NumberOfCar", Name = "NumberOfCar", ResourceType = typeof(Resources.Resource))]
            NumberOfCar = 25,
            [Display(Description = "TypeOfCar", Name = "TypeOfCar", ResourceType = typeof(Resources.Resource))]
            TypeOfCar = 26,
            [Display(Description = "CompanyOfCar", Name = "CompanyOfCar", ResourceType = typeof(Resources.Resource))]
            CompanyOfCar = 27,
            [Display(Description = "SystemOfCar", Name = "SystemOfCar", ResourceType = typeof(Resources.Resource))]
            SystemOfCar = 28,
            [Display(Description = "TipOfCar", Name = "TipOfCar", ResourceType = typeof(Resources.Resource))]
            TipOfCar = 29,
            [Display(Description = "ModelOfCar", Name = "ModelOfCar", ResourceType = typeof(Resources.Resource))]
            ModelOfCar = 30,
            [Display(Description = "TypeOfSokht", Name = "TypeOfSokht", ResourceType = typeof(Resources.Resource))]
            TypeOfSokht = 31,
            [Display(Description = "PriceOfCar", Name = "PriceOfCar", ResourceType = typeof(Resources.Resource))]
            PriceOfCar = 32,
            [Display(Description = "ImageOfCarKart", Name = "ImageOfCarKart", ResourceType = typeof(Resources.Resource))]
            ImageOfCarKart = 34,
          
        }

        public static string GetEnumDescription(Type enumType, string name)
        {
            string desc = string.Empty;
            try
            {
                var fieldInfo = enumType.GetField(name);
                var descriptionAttributes = fieldInfo.GetCustomAttributes(typeof(DisplayAttribute), false) as DisplayAttribute[];

                if (descriptionAttributes == null || descriptionAttributes.Length == 0)
                    desc = name;

                if (descriptionAttributes[0].ResourceType != null)
                {
                    object obj = null;
                    var resource = descriptionAttributes[0].ResourceType.GetProperty("ResourceManager").GetValue(null, null) as ResourceManager;
                    desc = resource.GetString(descriptionAttributes[0].Name);
                }
                else
                {
                    desc = descriptionAttributes[0].Name;
                }
            }
            catch
            {
                desc = name;
            }

            return desc;
        }
        public static DataTable EnumToDataTableByResource(Type enumType)
        {
            DataTable table = new DataTable();
    
            table.Columns.Add("Id", Enum.GetUnderlyingType(enumType));
            table.Columns.Add("Value", typeof(string));
            table.Columns.Add("Desc", typeof(string));

            foreach (string name in Enum.GetNames(enumType))
            {
                string desc = string.Empty;
                try
                {
                    var fieldInfo = enumType.GetField(name.ToString());
                    var descriptionAttributes = fieldInfo.GetCustomAttributes(typeof(DisplayAttribute), false) as DisplayAttribute[];

                    if (descriptionAttributes == null || descriptionAttributes.Length == 0)
                        desc = name.ToString();

                    if (descriptionAttributes[0].ResourceType != null)
                    {
                        object obj = null;
                        var resource = descriptionAttributes[0].ResourceType.GetProperty("ResourceManager").GetValue(null,null) as ResourceManager;
                        desc = resource.GetString(descriptionAttributes[0].Name);
                    }
                    else
                    {
                        desc =  descriptionAttributes[0].Name;
                    }
                }
                catch
                {
                    desc = name;
                }
                table.Rows.Add(Enum.Parse(enumType, name), name, desc);
            }

            return table;
        }
        public static string DescriptionAttr<T>(this T source)
        {
            FieldInfo fi = source.GetType().GetField(source.ToString());

            DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(
                typeof(DescriptionAttribute), false);

            if (attributes != null && attributes.Length > 0) return attributes[0].ToString();
            else return source.ToString();
        }
       public enum EnumDayOfWeek
        {
            [Display(Description = "Sunday", Name = "Sunday", ResourceType = typeof(Resources.Resource))]
            Sunday = 1,
            [Display(Description = "Monday", Name = "Monday", ResourceType = typeof(Resources.Resource))]
            Monday = 2,
            [Display(Description = "Tuesday", Name = "Tuesday", ResourceType = typeof(Resources.Resource))]
            Tuesday = 3,
            [Display(Description = "Wednesday", Name = "Wednesday", ResourceType = typeof(Resources.Resource))]
            Wednesday = 4,
            [Display(Description = "Thursday", Name = "Thursday", ResourceType = typeof(Resources.Resource))]
            Thursday = 5,
            [Display(Description = "Friday", Name = "Friday", ResourceType = typeof(Resources.Resource))]
            Friday = 6,
            [Display(Description = "Saturday", Name = "Saturday", ResourceType = typeof(Resources.Resource))]
            Saturday = 0
        }
        public static string GetEnumOptions(Type enumType)
        {
            var options = new StringBuilder();
            foreach (var value in Enum.GetValues(enumType))
            {
                var field = enumType.GetField(value.ToString());
                var displayAttr = Attribute.GetCustomAttribute(field, typeof(DisplayAttribute)) as DisplayAttribute;
                var displayName = displayAttr != null
                                  ? displayAttr.GetName() // از Resource می‌خونه
                                  : value.ToString();

                options.AppendFormat("<option value='{0}'>{1}</option>", (int)value, displayName);
            }

            return options.ToString();
        }
        public static string GetEnumDisplayName<T>(int value)
        {
            Type type = typeof(T);
            string name = Enum.GetName(type, value);
            if (name == null) return "";

            MemberInfo[] memInfo = type.GetMember(name);
            if (memInfo != null && memInfo.Length > 0)
            {
                object[] attrs = memInfo[0].GetCustomAttributes(typeof(DisplayAttribute), false);
                if (attrs != null && attrs.Length > 0)
                {
                    DisplayAttribute disp = (DisplayAttribute)attrs[0];
                    if (disp.ResourceType != null && !string.IsNullOrEmpty(disp.Name))
                    {
                        // استفاده از ResourceManager برای دریافت مقدار فارسی
                        var prop = disp.ResourceType.GetProperty(disp.Name,
                            BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic);
                        if (prop != null)
                        {
                            object val = prop.GetValue(null, null);
                            return val != null ? val.ToString() : disp.Name;
                        }
                    }
                    return disp.Name; // اگر ResourceType تعریف نشده بود، خود Name را برگردان
                }
            }

            return name; // اگر DisplayAttribute نبود، نام enum را برگردان
        }
        public enum ExpertiseFieldType : byte
        {
            TextBox = 1,        // متن کوتاه
            DropDown = 2,       // لیست انتخابی
            CheckBox = 3,       // بله / خیر
            TextArea = 4,       // متن بلند
            Number = 5,         // عدد
            RadioButton = 6,    // انتخاب تکی
            Date = 7,           // تاریخ
            FileUpload = 8      // آپلود فایل (عکس، PDF)
        }


    }
}