using Common.Domain;
using Common.Domain.Exceptions;
using Common.Domain.Utilities;
using Common.Domain.ValueObjects;
using Shop.Domain.CategoryAgg.Service;

namespace Shop.Domain.CategoryAgg
{
    public class Category : AggregateRoot
    {
        public Category(string title, string slug, 
            SeoData seoData, long? parentId,
            ICategoryDomainService domainService)
        {
            if (string.IsNullOrWhiteSpace(slug))
                slug = GenerateSlugFromTitle();

            Guard(title, slug, domainService);
            Title = title;
            Slug = slug;
            SeoData = seoData;
            ParentId = parentId;
        }

        public string Title { get; private set; }
        public string Slug { get; private set; }
        public SeoData SeoData { get; private set; }
        public long? ParentId { get; private set; }

        private readonly List<Category> _children = new List<Category>();
        public IReadOnlyList<Category> Children => _children.AsReadOnly();

        public void Edit(string title, string slug,
            SeoData seoData, long? parentId,
            ICategoryDomainService domainService)
        {
            if (string.IsNullOrWhiteSpace(slug))
                slug = GenerateSlugFromTitle();

            Guard(title, slug,domainService);
            Title = title;
            Slug = slug;
            SeoData = seoData;
            ParentId = parentId;     
        }
        public void Guard(string title, string slug, ICategoryDomainService domainService)
        {
            NullOrEmptyDomainDataException.CheckString(title, nameof(title));
            NullOrEmptyDomainDataException.CheckString(slug, nameof(slug));

            if (slug != Slug)
                if (domainService.IsSlugExist(slug))
                    throw new SlugDuplicateException();
        }
        public void AddChild(Category child)
        {
            if(child == null)
                throw new InvalidDomainDataException("زیرمجموعه نمی‌تواند خالی باشد.");

            // جلوگیری از افزودن خودش به عنوان فرزند 
            if (child.Id == Id)
                throw new InvalidDomainDataException("نمی‌توان خودش را به عنوان زیرمجموعه اضافه کرد.");

            if(_children.Any(x => x.Slug == child.Slug))
                 throw new InvalidDomainDataException("این زیرمجموعه قبلاً اضافه شده است.");

            _children.Add(child);   
        }

        public void RemoveChild(long childId)
        {
            var child = _children.FirstOrDefault(x => x.Id == childId);
            if (child == null)
                throw new InvalidDomainDataException("زیرمجموعه یافت نشد.");

            _children.Remove(child);
        }
        public void EditChild(long childId, string title, string slug,
            SeoData seoData, ICategoryDomainService domainService)
        {
            var child = _children.FirstOrDefault(x => x.Id == childId);
            if (child == null)
                throw new InvalidDomainDataException("زیرمجموعه یافت نشد.");
            child.Edit(title, slug, seoData,childId, domainService);
        }

        /// <summary>
        /// متد ساخت slug
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidDomainDataException"></exception>
        private string GenerateSlugFromTitle()
        {
            if (string.IsNullOrWhiteSpace(Title))
                throw new InvalidDomainDataException("عنوان نمی‌تواند خالی باشد.");

            var slug = SlugHelper.GenerateSlug(Title);

            if (string.IsNullOrWhiteSpace(slug))
                throw new InvalidDomainDataException("امکان تولید slug معتبر از عنوان وجود ندارد.");

            return slug;
        }
    }
}
