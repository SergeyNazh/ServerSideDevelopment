using System.Buffers;
using System.Security.Cryptography;
using System.Text;

namespace WebApp.Services.Hash
{
    internal sealed class MD5HashService : IHashService
    {
        public string ComputeHash(string input)
        {
            var inputSizeInBytes = Encoding.UTF8.GetByteCount(input);
            var inputBytesBuffer = ArrayPool<byte>.Shared.Rent(inputSizeInBytes);

            var bytesWrited = Encoding.UTF8.GetBytes(input, inputBytesBuffer);

            var hashBytesBuffer = ArrayPool<byte>.Shared.Rent(MD5.HashSizeInBytes);

            bytesWrited = MD5.HashData(inputBytesBuffer.AsSpan(0, bytesWrited), hashBytesBuffer);

            var hash = Convert.ToHexStringLower(hashBytesBuffer.AsSpan(0, bytesWrited));

            ArrayPool<byte>.Shared.Return(inputBytesBuffer);
            ArrayPool<byte>.Shared.Return(hashBytesBuffer);

            return hash;
        }
    }
}
