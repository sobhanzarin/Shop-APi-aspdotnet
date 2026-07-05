using Common.Domain;
using Common.Domain.Exceptions;
using Shop.Domain.CommentAgg.Enums;
using Shop.Domain.CommentAgg.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shop.Domain.CommentAgg
{
    public class Comment : AggregateRoot
    {
        public long UserId { get; private set; }
        public long ProductId { get; private set; }
        public string Text { get; private set; }
        public CommentStatus Status { get; private set; }
        public long? ParentId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? LastUpdate { get; private set; }

        // کپسوله سازی Replies
        private readonly List<Comment> _replies = new List<Comment>();
        public IReadOnlyList<Comment> Replies => _replies.AsReadOnly();

        private Comment() { }

        public Comment(long userId, long productId, string text,
            CommentStatus status, long? parentId, DateTime createdAt,
            ICommentDomainService domainService)
        {
            UserId = userId;
            ProductId = productId;
            ParentId = parentId;

            Guard(text, domainService);

            Text = text;
            Status = CommentStatus.Pending;
            CreatedAt = createdAt;
        }

        // متد ویرایش متن نظر
        public void EditText(string newText ,ICommentDomainService domainService)
        {
            Guard(newText, domainService);
            Text = newText;
            Status = CommentStatus.Pending;
            LastUpdate = DateTime.Now;
        }

        // متد تغییر وضعیت
        public void ChangeStatus(CommentStatus status)
        {
            Status = status;
            LastUpdate = DateTime.Now;
        }

        // افزودن پاسخ به این نظر
        public void AddReply(Comment reply)
        {
            if (reply == null)
                throw new InvalidDomainDataException("پاسخ نمی‌تواند خالی باشد.");

  
            if (reply.Id == Id)
                throw new InvalidDomainDataException("نمی‌توان خودش را به عنوان پاسخ اضافه کرد.");

            if (ParentId != null)
                throw new InvalidDomainDataException("امکان پاسخ به یک پاسخ وجود ندارد (فقط یک سطح عمق مجاز است).");

            if (_replies.Any(r => r.UserId == reply.UserId && r.Text == reply.Text))
                throw new InvalidDomainDataException("پاسخ تکراری ثبت شده است.");

            _replies.Add(reply);
        }

        // حذف پاسخ
        public void RemoveReply(long replyId)
        {
            var reply = _replies.FirstOrDefault(x => x.Id == replyId);
            if (reply == null)
                throw new InvalidDomainDataException("پاسخ یافت نشد");

            _replies.Remove(reply);
        }

        // اعتبارسنجی
        public void Guard(string text, ICommentDomainService domainService)
        {
            NullOrEmptyDomainDataException.CheckString(text, nameof(text));
        if(text.Length < 5)
                throw new InvalidDomainDataException("متن نظر باید حداقل ۵ کاراکتر باشد.");

        if(text.Length > 100)
                throw new InvalidDomainDataException("متن نظر نمی‌تواند بیش از ۱۰۰۰ کاراکتر باشد.");

        if(!domainService.UserExists(UserId))
                throw new InvalidDomainDataException("کاربر معتبر نیست.");
        if(!domainService.ProductExists(ProductId))
                throw new InvalidDomainDataException("محصول معتبر نیست.");
        }
        public void Approve() => ChangeStatus(CommentStatus.Accepted);
        public void Reject() => ChangeStatus(CommentStatus.Rejected);
    }
}
