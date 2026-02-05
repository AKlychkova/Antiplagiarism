using FileAnalysis.Entities;
using JetBrains.Annotations;

namespace FileAnalysis.Tests.Entities;

[TestSubject(typeof(StoragePath))]
public class StoragePathTest
{
    [Fact]
    public void Ctor_WithValidSegments_CreatesInstance()
    {
        // Act
        var path = new StoragePath("folder", "sub", "file");

        // Assert
        Assert.Equal(["folder", "sub", "file"], path.Segments);
    }
    
    [Fact]
    public void Ctor_TrimsSegments()
    {
        // Act
        var path = new StoragePath("  folder  ", " sub ");

        // Assert
        Assert.Equal(["folder", "sub"], path.Segments);
    }

    [Fact]
    public void Ctor_WithEmptySegments_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new StoragePath());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Ctor_WithEmptySegment_Throws(string segment)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new StoragePath("valid", segment));
    }
    
    public static IEnumerable<object[]> InvalidSegments => 
        Path.GetInvalidPathChars()
            .Select(c => new object[] { $"abc{c}def" });

    [Theory]
    [MemberData(nameof(InvalidSegments))]
    public void Ctor_WithInvalidPathChar_Throws(string segment)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new StoragePath(segment));
    }
    
    public static IEnumerable<object?[]> EqualsCases =>
    [
        [new StoragePath("a"),      new StoragePath("a"),      true],
        [new StoragePath("a", "b"), new StoragePath("a", "b"), true],
        [new StoragePath("a", "b"), new StoragePath("a", "c"), false],
        [new StoragePath("a", "b"), new StoragePath("b", "a"), false],
        [new StoragePath("a"),      new StoragePath("a", "b"), false],
        [new StoragePath("a"),      null,                                     false]
    ];

    [Theory]
    [MemberData(nameof(EqualsCases))]
    public void Equals_WorksCorrectly(
        StoragePath left,
        StoragePath? right,
        bool expected)
    {
        // Act
        var actual = left.Equals(right);
        
        // Assert
        Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void GetHashCode_EqualObjects_HaveSameHash()
    {
        // Arrange
        var p1 = new StoragePath("a", "b", "c");
        var p2 = new StoragePath("a", "b", "c");
        
        // Act
        var hash1 = p1.GetHashCode();
        var hash2 = p2.GetHashCode();

        // Assert
        Assert.Equal(hash1, hash2);
    }
}