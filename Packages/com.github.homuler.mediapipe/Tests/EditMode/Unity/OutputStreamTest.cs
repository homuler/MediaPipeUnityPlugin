// Use of this source code is governed by an MIT-style
// license that can be found in the LICENSE file or at
// https://opensource.org/licenses/MIT.

using NUnit.Framework;

namespace Mediapipe.Unity.Tests
{
  public class OutputStreamTest
  {
    [Test]
    public void NativeCallback_ShouldUseNonGenericEntryPoint()
    {
      var method = OutputStreamCallbacks.Callback.Method;
      Assert.True(method.IsStatic);
      Assert.False(method.IsGenericMethod);
      Assert.False(method.DeclaringType.IsGenericType);
      Assert.True(method.IsDefined(typeof(AOT.MonoPInvokeCallbackAttribute), false));
    }

    [Test]
    public void AddListener_ShouldRouteDifferentPacketTypesInTheSameGraph()
    {
      const string config = @"
input_stream: ""number""
input_stream: ""flag""
output_stream: ""number_out""
output_stream: ""flag_out""
node {
  calculator: ""PassThroughCalculator""
  input_stream: ""number""
  output_stream: ""number_out""
}
node {
  calculator: ""PassThroughCalculator""
  input_stream: ""flag""
  output_stream: ""flag_out""
}";
      using var graph = new CalculatorGraph(config);
      using var numbers = new OutputStream<int>(graph, "number_out", false);
      using var flags = new OutputStream<bool>(graph, "flag_out", false);

      int? number = null;
      bool? flag = null;
      numbers.AddListener((_, args) => number = args.packet.Get());
      flags.AddListener((_, args) => flag = args.packet.Get());

      graph.StartRun();
      graph.AddPacketToInputStream("number", Packet.CreateIntAt(42, 1));
      graph.AddPacketToInputStream("flag", Packet.CreateBoolAt(true, 1));
      graph.CloseAllPacketSources();
      graph.WaitUntilDone();

      Assert.AreEqual(42, number);
      Assert.AreEqual(true, flag);
    }
  }
}
