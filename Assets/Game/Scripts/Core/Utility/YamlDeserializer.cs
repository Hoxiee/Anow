using System.IO;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Game.Scripts.Core.Utility
{
    public static class YamlDeserializer
    {
        public static T TryDeserialize<T>(string input)
        {
            return Deserialize<T, string>(input);
        }

        public static T TryDeserialize<T>(TextReader input)
        {
            return Deserialize<T, TextReader>(input);
        }

        private static T Deserialize<T, TW>(TW input)
        {
            try
            {
                var deserialize = new DeserializerBuilder()
                    .WithNamingConvention(UnderscoredNamingConvention.Instance)
                    .IncludeNonPublicProperties()
                    .IgnoreUnmatchedProperties()
                    .Build();

                return input switch
                {
                    TextReader reader => deserialize.Deserialize<T>(reader),
                    string inputString => deserialize.Deserialize<T>(inputString),
                    _ => default
                };
            }
            catch (YamlException)
            {
                return default;
            }
        }
    }
}