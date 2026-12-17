namespace NetActive.CleanArchitecture.Tests
{
    using NetActive.CleanArchitecture.Application.Mapping;

    [TestClass]
    public class BaseMapperTests
    {
        [TestMethod]
        public void Instance_Should_MapUsingConfiguredProfile()
        {
            var result = TestMapper.Instance.Map<Target>(new Source { Value = "test" });

            Assert.AreEqual("test", result.Value);
        }

        private sealed class TestMapper : BaseMapper<TestProfile>
        {
        }

        public sealed class TestProfile : AutoMapper.Profile
        {
            public TestProfile()
            {
                CreateMap<Source, Target>();
            }
        }

        public sealed class Source
        {
            public required string Value { get; set; }
        }

        public sealed class Target
        {
            public required string Value { get; set; }
        }
    }
}