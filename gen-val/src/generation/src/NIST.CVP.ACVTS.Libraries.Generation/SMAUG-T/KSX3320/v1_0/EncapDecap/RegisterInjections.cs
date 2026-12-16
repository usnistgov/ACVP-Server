// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System.Collections.Generic;
using Autofac;
using NIST.CVP.ACVTS.Libraries.Common;
using NIST.CVP.ACVTS.Libraries.Generation.Core;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Async;
using NIST.CVP.ACVTS.Libraries.Generation.Core.DeSerialization;
using NIST.CVP.ACVTS.Libraries.Generation.Core.JsonConverters;
using NIST.CVP.ACVTS.Libraries.Generation.Core.Parsers;
using NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap.ContractResolvers;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap;

public class RegisterInjections : ISupportedAlgoModeRevisions
{
    public IEnumerable<AlgoMode> SupportedAlgoModeRevisions => new List<AlgoMode>
    {
        AlgoMode.SMAUG_T_EncapDecap_KSX3320
    };

    /// <summary>
    /// Registers the EncapDecap generator, validator, factories and contract resolvers with the container
    /// </summary>
    /// <param name="builder">The Autofac container builder</param>
    /// <param name="algoMode">The algorithm, mode and revision being registered</param>
    public void RegisterTypes(ContainerBuilder builder, AlgoMode algoMode)
    {
        builder.RegisterType<Generator<Parameters, TestVectorSet, TestGroup, TestCase>>().AsImplementedInterfaces();
        builder.RegisterType<ParameterChecker<Parameters>>().AsImplementedInterfaces();

        builder.RegisterType<TestCaseGeneratorFactory>().AsImplementedInterfaces();
        builder.RegisterType<TestCaseGeneratorFactoryFactoryAsync<TestVectorSet, TestGroup, TestCase>>().AsImplementedInterfaces();
        builder.RegisterType<TestCaseValidatorFactory>().AsImplementedInterfaces();
        builder.RegisterType<TestVectorFactory<Parameters, TestVectorSet, TestGroup, TestCase>>().AsImplementedInterfaces();
        builder.RegisterType<TestGroupGeneratorFactory>().AsImplementedInterfaces();
        builder.RegisterType<ParameterValidator>().AsImplementedInterfaces();
        builder.RegisterType<ParameterParser<Parameters>>().AsImplementedInterfaces();

        builder.RegisterType<ValidatorAsync<TestVectorSet, TestGroup, TestCase>>().AsImplementedInterfaces();
        builder.RegisterType<ResultValidatorAsync<TestGroup, TestCase>>().AsImplementedInterfaces();
        builder.RegisterType<DynamicParser>().AsImplementedInterfaces();

        builder.RegisterType<JsonConverterProvider>().AsImplementedInterfaces();
        builder.RegisterType<ContractResolverFactory>().AsImplementedInterfaces();
        builder.RegisterType<VectorSetSerializer<TestVectorSet, TestGroup, TestCase>>().AsImplementedInterfaces();
        builder.RegisterType<VectorSetDeserializer<TestVectorSet, TestGroup, TestCase>>().AsImplementedInterfaces();
    }
}
