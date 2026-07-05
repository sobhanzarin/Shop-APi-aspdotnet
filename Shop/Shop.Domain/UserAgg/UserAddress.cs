using Common.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.UserAgg
{
    public class UserAddress : BaseEntity
    {
        public UserAddress(string province, string city, string postalCode, 
            string phoneNumber, string name, string family, string nationalCode)
        {
            Guard(province,  city,  postalCode,
             phoneNumber,  name,  family,  nationalCode);
            Province = province;
            City = city;
            PostalCode = postalCode;
            PhoneNumber = phoneNumber;
            Name = name;
            Family = family;
            NationalCode = nationalCode;
            IsActive = false;
        }

        public long UserId { get; internal set; }
        public string Province { get; private set; }
        public string City { get; private set; }
        public string PostalCode { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Name { get; private set; }
        public string Family { get; private set; }
        public string NationalCode { get; private set; }
        public bool IsActive { get; private set; }


        public void Edit(string province, string city, string postalCode,
         string phoneNumber, string name, string family, string nationalCode)
        {
            Guard(province, city, postalCode,
             phoneNumber, name, family, nationalCode);
            Province = province;
            City = city;
            PostalCode = postalCode;
            PhoneNumber = phoneNumber;
            Name = name;
            Family = family;
            NationalCode = nationalCode;
        }
        public void Guard(string province, string city, string postalCode,
            string phoneNumber, string name, string family, string nationalCode)
        {
            // چک کردن خالی ای null نبودن ورودی ها
            ValidationNotNullOrEmpty(
                (nameof(province), province),
                (nameof(city), city),
                (nameof(phoneNumber), phoneNumber),
                (nameof(name), name),
                (nameof(family), family)
                );
            if (IranianNationalCodeChecker.IisValid(nationalCode) == false)
                throw new ArgumentException("کدملی نامعتبر است.");
        }

        // متد Active کردن آدرس کاربر
        public void SetActive() => IsActive = true;


        // متد برای چک کردن خالی یا null نبودن مقادیر آدرس
        public void ValidationNotNullOrEmpty(params (string Name, string Value)[] parameters )
        {
            foreach (var (name, value) in parameters)
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException($"پارامتر {name} نمی‌تواند null یا خالی باشد.", name);
            }

        }
    }
}
