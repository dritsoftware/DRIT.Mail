namespace DRIT.Mail.Validation
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using DRIT.Mail.Pst.PhysicalLayout;
    using DRIT.Mail.Pst.Validation;

    /// <summary>
    /// Represents the ValidationResults class.
    /// </summary>
    public class ValidationResults
    {
        private readonly List<string> items = new List<string>();

        /// <summary>
        /// The IsValid method.
        /// </summary>
        public bool IsValid => this.items.Count == 0;

        /// <summary>
        /// The Items method.
        /// </summary>
        public IReadOnlyList<string> Items => this.items;

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        public void Add(string message)
        {
            if (message != null)
            {
                this.items.Add(message);
            }
        }

        /// <summary>
        /// The AddRange method.
        /// </summary>
        public void AddRange(IEnumerable<string> messages)
        {
            if (messages != null)
            {
                foreach (var m in messages)
                {
                    this.Add(m);
                }
            }
        }
    }

    /// <summary>
    /// Represents the MailValidator class.
    /// </summary>
    public static class MailValidator
    {
        /// <summary>
        /// The ValidatePst method.
        /// </summary>
        public static ValidationResults ValidatePst(string fileName)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            var results = new ValidationResults();
            try
            {
                using var pst = new PstFile(fileName);
                var validator = new PstValidator(pst);
                validator.Validate();
                results.AddRange(validator.Results.Items);
            }
            catch (Exception ex)
            {
                results.Add("PST validation failed: " + ex.Message);
            }

            return results;
        }

        /// <summary>
        /// The ValidatePst method.
        /// </summary>
        public static ValidationResults ValidatePst(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            var results = new ValidationResults();
            try
            {
                using var pst = new PstFile(stream);
                var validator = new PstValidator(pst);
                validator.Validate();
                results.AddRange(validator.Results.Items);
            }
            catch (Exception ex)
            {
                results.Add("PST validation failed: " + ex.Message);
            }

            return results;
        }

        /// <summary>
        /// The ValidateMsg method.
        /// </summary>
        public static ValidationResults ValidateMsg(string fileName)
        {
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            var results = new ValidationResults();
            try
            {
                var msg = Msg.MsgMapiMessage.Load(fileName);
                if (msg == null)
                {
                    results.Add("MSG file could not be loaded.");
                }
            }
            catch (Exception ex)
            {
                results.Add("MSG validation failed: " + ex.Message);
            }

            return results;
        }

        /// <summary>
        /// The ValidateMsg method.
        /// </summary>
        public static ValidationResults ValidateMsg(Stream stream)
        {
            if (stream == null) throw new ArgumentNullException(nameof(stream));
            var results = new ValidationResults();
            try
            {
                var msg = Msg.MsgMapiMessage.Load(stream);
                if (msg == null)
                {
                    results.Add("MSG file could not be loaded.");
                }
            }
            catch (Exception ex)
            {
                results.Add("MSG validation failed: " + ex.Message);
            }

            return results;
        }
    }
}
