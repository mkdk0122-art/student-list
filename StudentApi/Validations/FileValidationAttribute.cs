using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace StudentApi.Validations
{
    public class FileValidationAttribute : ValidationAttribute
    {
        private readonly string[] _allowedExtensions;
        private readonly long _maxFileSize;

        public FileValidationAttribute(string[] allowedExtensions, long maxFileSize)
        {
            _allowedExtensions = allowedExtensions;
            _maxFileSize = maxFileSize;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                // Check if file is provided
                if (file == null || file.Length == 0)
                {
                    return ValidationResult.Success; // Let Required attribute handle empty files
                }

                // Check file size
                if (file.Length > _maxFileSize)
                {
                    return new ValidationResult($"File size cannot exceed {_maxFileSize / (1024 * 1024)}MB");
                }

                // Check file extension
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (string.IsNullOrEmpty(extension) || !_allowedExtensions.Contains(extension))
                {
                    return new ValidationResult($"Allowed file types: {string.Join(", ", _allowedExtensions)}");
                }

                // Optional: Check MIME type for additional security
                if (!IsValidMimeType(file))
                {
                    return new ValidationResult("Invalid file type");
                }
            }

            return ValidationResult.Success;
        }

        private bool IsValidMimeType(IFormFile file)
        {
            // Basic MIME type validation - extend as needed
            var validMimeTypes = new[]
            {
                "image/jpeg", "image/jpg", "image/png", "image/gif",
                "application/pdf", "application/msword",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            };

            return validMimeTypes.Contains(file.ContentType.ToLower());
        }
    }
}