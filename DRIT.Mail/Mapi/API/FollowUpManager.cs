namespace DRIT.Mail.Mapi.API
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using DRIT.Mail.Mapi.Property;

    /// <summary>
    ///     Provides static methods for working with voting buttons, follow-up flags,
    ///     and color categories on <see cref="MapiMessage"/> objects.
    /// </summary>
    public static class FollowUpManager
    {
        private const ushort VerbStreamVersion = 0x010C;

        /// <summary>
        ///     Adds a single voting button to the specified message.
        /// </summary>
        /// <param name="message">The message to modify.</param>
        /// <param name="buttonLabel">The label of the voting button to add.</param>
        public static void AddVotingButton(MapiMessage message, string buttonLabel)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            if (string.IsNullOrEmpty(buttonLabel)) throw new ArgumentException("Button label must not be null or empty.", nameof(buttonLabel));

            var buttons = new List<string>(GetVotingButtons(message));
            if (!buttons.Contains(buttonLabel, StringComparer.Ordinal))
            {
                buttons.Add(buttonLabel);
            }
            SetVotingButtons(message, buttons);
        }

        /// <summary>
        ///     Removes a single voting button from the specified message.
        /// </summary>
        /// <param name="message">The message to modify.</param>
        /// <param name="buttonLabel">The label of the voting button to remove.</param>
        public static void RemoveVotingButton(MapiMessage message, string buttonLabel)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            var buttons = new List<string>(GetVotingButtons(message));
            buttons.RemoveAll(b => string.Equals(b, buttonLabel, StringComparison.Ordinal));
            SetVotingButtons(message, buttons);
        }

        /// <summary>
        ///     Removes all voting buttons from the specified message.
        /// </summary>
        /// <param name="message">The message to modify.</param>
        public static void ClearVotingButtons(MapiMessage message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            SetVotingButtons(message, new List<string>());
        }

        /// <summary>
        ///     Gets the collection of voting button labels from the specified message.
        /// </summary>
        /// <param name="message">The message to read voting buttons from.</param>
        /// <returns>An <see cref="IList{String}"/> of voting button labels.</returns>
        public static IList<string> GetVotingButtons(MapiMessage message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            var verbStream = message.GetBinary(PropertySetIdentifier.Common, Constants.PidLidVerbStream);
            if (verbStream == null || verbStream.Length < 4)
            {
                return new List<string>();
            }

            return DeserializeVerbStream(verbStream);
        }

        /// <summary>
        ///     Sets the follow-up options (including voting buttons) on the specified message.
        /// </summary>
        /// <param name="message">The message to modify.</param>
        /// <param name="options">The follow-up options to apply.</param>
        public static void SetOptions(MapiMessage message, FollowUpOptions options)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            if (options == null) throw new ArgumentNullException(nameof(options));

            if (options.VotingButtons != null)
            {
                var buttons = ParseVotingButtonsString(options.VotingButtons);
                SetVotingButtons(message, buttons);
            }
        }

        /// <summary>
        ///     Gets the follow-up options (including voting buttons) from the specified message.
        /// </summary>
        /// <param name="message">The message to read options from.</param>
        /// <returns>A <see cref="FollowUpOptions"/> instance with the current voting buttons.</returns>
        public static FollowUpOptions GetOptions(MapiMessage message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            var buttons = GetVotingButtons(message);
            return new FollowUpOptions
            {
                VotingButtons = buttons.Count > 0 ? string.Join(";", buttons) : null
            };
        }

        /// <summary>
        ///     Adds a color category to the specified message.
        /// </summary>
        /// <param name="message">The message to modify.</param>
        /// <param name="category">The category name to add.</param>
        public static void AddCategory(MapiMessage message, string category)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));
            if (string.IsNullOrEmpty(category)) throw new ArgumentException("Category must not be null or empty.", nameof(category));

            var categories = new List<string>(GetCategories(message));
            if (!categories.Contains(category, StringComparer.Ordinal))
            {
                categories.Add(category);
            }
            message.Keywords = categories.ToArray();
        }

        /// <summary>
        ///     Removes a color category from the specified message.
        /// </summary>
        /// <param name="message">The message to modify.</param>
        /// <param name="category">The category name to remove.</param>
        public static void RemoveCategory(MapiMessage message, string category)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            var categories = new List<string>(GetCategories(message));
            categories.RemoveAll(c => string.Equals(c, category, StringComparison.Ordinal));
            message.Keywords = categories.Count > 0 ? categories.ToArray() : null;
        }

        /// <summary>
        ///     Removes all color categories from the specified message.
        /// </summary>
        /// <param name="message">The message to modify.</param>
        public static void ClearCategories(MapiMessage message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            message.Keywords = null;
        }

        /// <summary>
        ///     Gets the list of color categories from the specified message.
        /// </summary>
        /// <param name="message">The message to read categories from.</param>
        /// <returns>An <see cref="IList{String}"/> of category names.</returns>
        public static IList<string> GetCategories(MapiMessage message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            var keywords = message.Keywords;
            if (keywords == null || keywords.Length == 0)
            {
                return new List<string>();
            }

            return new List<string>(keywords);
        }

        private static void SetVotingButtons(MapiMessage message, List<string> buttons)
        {
            if (buttons.Count == 0)
            {
                message.SetBinary(PropertySetIdentifier.Common, Constants.PidLidVerbStream, null);
                return;
            }

            var data = SerializeVerbStream(buttons);
            message.SetBinary(PropertySetIdentifier.Common, Constants.PidLidVerbStream, data);
        }

        private static List<string> ParseVotingButtonsString(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return new List<string>();
            }

            return value.Split(';')
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .ToList();
        }

        private static byte[] SerializeVerbStream(List<string> buttons)
        {
            using (var ms = new System.IO.MemoryStream())
            using (var writer = new System.IO.BinaryWriter(ms, Encoding.Unicode))
            {
                writer.Write((ushort)VerbStreamVersion);
                writer.Write((ushort)buttons.Count);

                foreach (var button in buttons)
                {
                    var stringBytes = Encoding.Unicode.GetBytes(button + "\0");
                    var cb = 4 + 1 + 4 + stringBytes.Length;
                    writer.Write((ushort)cb);
                    writer.Write(0u);
                    writer.Write((byte)0);
                    writer.Write(0u);
                    writer.Write(stringBytes);
                }

                return ms.ToArray();
            }
        }

        private static List<string> DeserializeVerbStream(byte[] data)
        {
            var result = new List<string>();

            if (data == null || data.Length < 4)
            {
                return result;
            }

            using (var ms = new System.IO.MemoryStream(data))
            using (var reader = new System.IO.BinaryReader(ms, Encoding.Unicode))
            {
                var version = reader.ReadUInt16();
                var count = reader.ReadUInt16();

                for (int i = 0; i < count; i++)
                {
                    if (ms.Position + 2 > ms.Length)
                    {
                        break;
                    }

                    var cb = reader.ReadUInt16();
                    if (cb < 9 || ms.Position + cb > ms.Length)
                    {
                        break;
                    }

                    var verbType = reader.ReadUInt32();
                    var responseRequested = reader.ReadByte();
                    var voteResponse = reader.ReadUInt32();

                    var remainingBytes = (int)(cb - 9);
                    var stringBytes = reader.ReadBytes(remainingBytes);

                    var label = Encoding.Unicode.GetString(stringBytes);
                    var nullIndex = label.IndexOf('\0');
                    if (nullIndex >= 0)
                    {
                        label = label.Substring(0, nullIndex);
                    }

                    if (label.Length > 0)
                    {
                        result.Add(label);
                    }
                }
            }

            return result;
        }
    }
}