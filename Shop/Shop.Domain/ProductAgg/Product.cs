using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Utilities;
using Common.Domain.ValueObjects;
using Microsoft.IdentityModel.Logging;
using Shop.Domain.ProductAgg.Service;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Shop.Domain.ProductAgg
{
    public class Product : AggregateRoot
    {
        private Product() { }

        public Product(string title, string imageName, string description,
            long categoryId, long subCategoryId, long secondarySubCategoryId,
            string slug, SeoData seoData, IProductDomainService domainService)
        {
            if (string.IsNullOrEmpty(slug))
                slug = GenerateSlugFromTitle();

            Guard(title, slug, imageName, description,
             domainService);
            Title = title;
            ImageName = imageName;
            Description = description;
            CategoryId = categoryId;
            SubCategoryId = subCategoryId;
            SecondarySubCategoryId = secondarySubCategoryId;
            Slug = slug;
            SeoData = seoData;
        }

        public string Title { get; private set; }
        public string ImageName { get; private set; }
        public string Description { get; private set; }
        public long CategoryId { get; private set; }
        public long SubCategoryId { get; private set; }
        public long SecondarySubCategoryId { get; private set; }
        public string Slug { get; private set; }
        public SeoData SeoData { get; private set; }
        // کپسوله سازی برای images
        private readonly List<ProductImage> _images = new List<ProductImage>();
        public IReadOnlyList<ProductImage> Images => _images.AsReadOnly();

        // کپسوله سازی برای Specification
        private readonly List<ProductSpecification> _productSpecifications = new List<ProductSpecification>();
        public IReadOnlyList<ProductSpecification> ProductSpecifications => _productSpecifications.AsReadOnly();

        // متد های Product
        public void Edit(string title, string imageName, string description,
           long categoryId, long subCategoryId, long secondarySubCategoryId,
           string slug, SeoData seoData, IProductDomainService domainService)
        {
            if (string.IsNullOrEmpty(slug))
                slug = GenerateSlugFromTitle();
                
            Guard( title,  slug,  imageName,  description,
             domainService);
            Title = title;
            ImageName = imageName;
            Description = description;
            CategoryId = categoryId;
            SubCategoryId = subCategoryId;
            SecondarySubCategoryId = secondarySubCategoryId;
            Slug = slug;
            SeoData = seoData;
        }
        public void AddImage(ProductImage image)
        {
            if (image == null)
                throw new InvalidDomainDataException("تصویر نمیتواند خالی باشد");

            if (_images.Count > 5)
                throw new InvalidDomainDataException("تصویر نمی‌توان بیش از ۵ تصویر اضافه کرد.");

            if (_images.Any(i => i.ImageName == image.ImageName))
                throw new InvalidOperationException("This image already exists.");

            _images.Add(image);

        }
        public void RemoveImage(long imageId)
        {
            var image = _images.FirstOrDefault(x => x.Id == imageId);
            if (image == null)
                throw new InvalidDomainDataException("تصویر وجود ندارد");

            _images.Remove(image);
        }

        public void AddSpecification(ProductSpecification specification)
        {
            if (specification == null)
                throw new InvalidDomainDataException("تصویر نمیتواند خالی باشد");

            if (_productSpecifications.Any(x => x.Key == specification.Key))
                throw new InvalidDomainDataException("این کلید مشخصات از قبل وجود دارد.");

            _productSpecifications.Add(specification);
        }

        public void RemoveProductSpecification(long specificationId)
        {
            var specification = _productSpecifications.FirstOrDefault(x => x.Id == specificationId);
            if (specification == null)
                throw new InvalidDomainDataException("مشخصات یافت نشد.");
            _productSpecifications.Remove(specification);
        }
        public void UpdateSpecification(long specificationId, string value)
        {
            var specification = _productSpecifications.FirstOrDefault(x => x.Id == specificationId);
            if (specification == null)
                throw new InvalidDomainDataException("مشخصات یافت نشد.");

            specification.SetValue(value);
        }

        public void Guard(string title, string slug, string imageName, string description,
            IProductDomainService domainService)
        {
            NullOrEmptyDomainDataException.CheckString(title, nameof(title));
            NullOrEmptyDomainDataException.CheckString(imageName, nameof(imageName));
            NullOrEmptyDomainDataException.CheckString(description, nameof(description));
            NullOrEmptyDomainDataException.CheckString(slug, nameof(slug));

            if (slug != Slug)
                if (domainService.SlugIsExist(slug))
                    throw new SlugDuplicateException();
        }
        /// <summary>
        /// متد ساخت slug
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidDomainDataException"></exception>
        private string GenerateSlugFromTitle()
        {
            if (string.IsNullOrWhiteSpace(Title))
                throw new InvalidDomainDataException("عنوان محصول نمی‌تواند خالی باشد.");

            var slug = SlugHelper.GenerateSlug(Title);

            if (string.IsNullOrWhiteSpace(slug))
                throw new InvalidDomainDataException("امکان تولید slug معتبر از عنوان وجود ندارد.");

            return slug;
        }
    }
    }
