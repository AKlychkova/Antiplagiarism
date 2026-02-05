using FileAnalysis.Entities;
using JetBrains.Annotations;

namespace FileAnalysis.Tests.Entities;

[TestSubject(typeof(Hash))]
public class HashTest
{
    private static readonly byte[] TestBytesArray =
    {
        0x9F, 0x86, 0xD0, 0x81, 0x88, 0x4C, 0x7D, 0x65,
        0x9A, 0x2F, 0xEA, 0xA0, 0xC5, 0x5A, 0xD0, 0x15,
        0xA3, 0xBF, 0x4F, 0x1B, 0x2B, 0x0B, 0x82, 0x2C,
        0xD1, 0x5D, 0x6C, 0x15, 0xB0, 0xF0, 0x0A, 0x08
    };

    private static readonly string TestHexString = "9F86D081884C7D659A2FEAA0C55AD015A3BF4F1B2B0B822CD15D6C15B0F00A08";

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    [InlineData(33)]
    public void Ctor_IncorrectLength_Throws(int length)
    {
        // Arrange
        byte[] bytes = new byte[length];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Hash(bytes));
    }

    [Fact]
    public void ToString_ReturnsHexString()
    {
        // Arrange
        var hash = new Hash(TestBytesArray);

        // Act
        string actual = hash.ToString();

        // Assert
        Assert.Equal(TestHexString, actual);
    }

    [Fact]
    public void Ctor_HexString_CreatesCorrectInstance()
    {
        //  Act
        var hash = new Hash(TestHexString);

        // Assert
        Assert.Equal(TestBytesArray, hash.Value);
    }

    [Fact]
    public void ToStringCast_ReturnsHexString()
    {
        // Arrange
        var hash = new Hash(TestBytesArray);

        // Act
        string actual = (string)hash;

        // Assert
        Assert.Equal(TestHexString, actual);
    }

    public static IEnumerable<object?[]> EqualsData
    {
        get
        {
            var newByteArray = TestBytesArray.ToArray();
            newByteArray[0] = 0xAA;
            return
            [
                [new Hash(TestBytesArray), new Hash(TestBytesArray), true],
                [new Hash(TestBytesArray), new Hash(newByteArray), false],
                [new Hash(TestBytesArray), null, false],
            ];
        }
    }

    [Theory]
    [MemberData(nameof(EqualsData))]
    public void Equals_WorkCorrectly(Hash hash1, Hash? hash2, bool expected)
    {
        // Act
        bool actual = hash1.Equals(hash2);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(EqualsData))]
    public void EqualsOperator(Hash? hash1, Hash? hash2, bool expected)
    { 
        // Act
        bool actual = hash1 == hash2;

        // Assert
        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [MemberData(nameof(EqualsData))]
    public void NonEqualsOperator(Hash? hash1, Hash? hash2, bool expected)
    { 
        // Arrange
        expected = !expected;
        
        // Act
        bool actual = hash1 != hash2;

        // Assert
        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [MemberData(nameof(EqualsData))]
    public void HashEqualsString(Hash hash1, Hash? hash2, bool expected)
    {
        // Act
        bool actual = hash1.Equals(hash2?.ToString());

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(EqualsData))]
    public void EqualsStringOperator(Hash? hash1, Hash? hash2, bool expected)
    { 
        // Act
        bool actual = hash2 == hash1?.ToString();

        // Assert
        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [MemberData(nameof(EqualsData))]
    public void NonEqualsStringOperator(Hash? hash1, Hash? hash2, bool expected)
    { 
        // Arrange
        expected = !expected;
        
        // Act
        bool actual = hash1 != hash2?.ToString();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetHashCodeForEquals()
    {
        // Arrange
        var hash1 = new Hash(TestBytesArray);
        var hash2 = new Hash(TestBytesArray);
        
        // Act & Assert
        Assert.Equal(hash1.GetHashCode(), hash2.GetHashCode());
    }
}