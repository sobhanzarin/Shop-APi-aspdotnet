
using Common.Domain;
using Shop.Domain.UserAgg.Enums;
using Shop.Domain.UserAgg.Services;
using System.Net;

namespace Shop.Domain.UserAgg
{
    public class User : AggregateRoot
    {
        public User(string name, string family, string phoneNumber, string email, string password ,GenderType gender,
            IDomainUserService userService)
        {
            Guard(phoneNumber, email, userService);
            Name = name;
            Family = family;
            PhoneNumber = phoneNumber;
            Email = email;
            PasswordHash = password;
            GenderEnum = gender;
        }

        public string Name { get; private set; }
        public string Family { get; private set; }
        public string PhoneNumber { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public GenderType GenderEnum { get; private set; }
        public List<UserRole> Roles { get; private set; }
        public List<Wallet> Wallets { get; private set; }
        public List<UserAddress> Addresses { get; private set; }

        // Edit و Update کاربران
        public void EditUser(string name, string family, string phoneNumber, string email, GenderType gender,
            IDomainUserService userService)
        {
            Guard(phoneNumber, email, userService);
            Name = name;
            Family = family;
            PhoneNumber = phoneNumber;
            Email = email;
            GenderEnum = gender;
        }
        // 
        public static User RegisterUser(string phoneNumber, string email, string password, IDomainUserService userService)
        {
            return new User("", "", phoneNumber, email, password, GenderType.Unknown, userService);
        }

        // اضافه کردن آدرس
        public void AddAddress (UserAddress address)
        {
            Addresses.Add(address);
        }

        // Edit & Update آدرس یا آدرس های کاربر
        public void UpdateAddress(UserAddress address)
        {
            var addressUser = Addresses.FirstOrDefault(f => f.Id == address.Id);
            if (addressUser != null)
                throw new InvalidOperationException("آدرس پیدا نشد");
            Addresses.Remove(addressUser);
            Addresses.Add(address);
        }
        // Delete کردن کاربر
        public void DeleteAddress(long addressId)
        {
            var addressUser = Addresses.FirstOrDefault(f => f.Id == addressId);
            if (addressUser != null)
                throw new InvalidOperationException("آدرس پیدا نشد");
            Addresses.Remove(addressUser);
        }

        // شارژ کردن Wallet
        public void ChargingWallet(Wallet wallet)
        {
            wallet.UserId = Id;
            Wallets.Add(wallet); 
        }

        // ست کردن Role کاربر
        public void SetRoles(List<UserRole> roles)
        {
            Roles.ForEach(r => r.UserId = Id);
            Roles.Clear();
            Roles.AddRange(roles);
        }

        // Guard
        public void Guard(string phoneNumber, string email, IDomainUserService userService)
        {
            if (phoneNumber.Length != 11)
                throw new InvalidDataException("شماره موبایل نامعتبر است");
            if (email.IsValidEmail() == false)
                throw new InvalidDataException("ایمیل وارد شده نامعتبر است");

            // چک کردن موبایل و ایمیل تکراری
            if (phoneNumber != PhoneNumber)
                if (userService.PhoneNumberExist(phoneNumber))
                    throw new InvalidDataException("شماره موبایل تکرای است.");
            if(email != Email)
                if(userService.IsEmailExist(email))
                    throw new InvalidDataException("ایمیل تکرای است.");

        }
    }   
}
