using System;
using Cilbox;
using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections.Specialized;
using System.Collections;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Threading;
using UnityEngine.SceneManagement;


namespace TestCilbox
{
	[CilboxTarget]
	public class CilboxTester : Cilbox.Cilbox
	{
		public override long MaxTimeoutLengthUs => 2000000; // 2 seconds.

		static HashSet<String> whiteListType = new HashSet<String>(){
			"Cilbox.CilboxPublicUtils",
			"TestCilbox.DisposeTester",
			"TestCilbox.Validator",
			"TestCilbox.TestEnum",
			"TestCilbox.TestUtil",
			"System.Math",
			"System.Array",
			"System.Action",
			"System.Boolean",
			"System.Byte",
			"System.Char",
			"System.Collections.Generic.Dictionary",
			"System.Comparison",
			"System.Func",
			"System.Predicate",
			"System.Collections.Generic.Dictionary+KeyCollection",
			"System.Collections.Generic.IEnumerable",
			"System.Double",
			"System.DateTime",
			"System.DayOfWeek",
			"System.Diagnostics.Stopwatch",
			"System.DivideByZeroException",
			"System.Exception",
			"System.Globalization.CultureInfo",
			"System.IDisposable",
			"System.IFormatProvider",
			"System.IndexOutOfRangeException",
			"System.Int16",
			"System.Int32",
			"System.Int64",
			"System.IntPtr",
			"System.MathF",
			"System.NullReferenceException",
			"System.Numerics.Vector2",
			"System.Object",
			"System.SByte",
			"System.Single",
			"System.String",
			"System.TimeSpan",
			"System.UInt16",
			"System.UInt32",
			"System.UInt64",
			"System.ValueTuple",
			"System.Void",
			"TestCilbox.Outer+Middle+Inner",
			"UnityEngine.Component",
			"UnityEngine.Debug",
			"UnityEngine.Events.UnityAction",
			"UnityEngine.Events.UnityEvent",
			"UnityEngine.GameObject", ///////////// HMMMMMMMMMMMM
			"UnityEngine.Material",
			"UnityEngine.MaterialPropertyBlock",
			"UnityEngine.Mathf",
			"UnityEngine.MeshRenderer",
			"UnityEngine.MonoBehaviour",   ///////////// HMMMMMMMMMMMM (Note this is needed for the 'ctor, long story)
			"UnityEngine.Object",
			"UnityEngine.Random",
			"UnityEngine.Renderer",
			"UnityEngine.Time",
			"UnityEngine.Texture",
			"UnityEngine.UI.Button+ButtonClickedEvent",
			"UnityEngine.UI.Button",
			"UnityEngine.UI.InputField",
			"UnityEngine.UI.InputField+OnChangeEvent",
			"UnityEngine.UI.Scrollbar",
			"UnityEngine.UI.Selectable",
			"UnityEngine.UI.Slider",
			"UnityEngine.UI.Text",
			"UnityEngine.TextAsset",
			"UnityEngine.Texture2D",
			"UnityEngine.Transform",
			"UnityEngine.Vector4",
			"UnityEngine.Vector3",
			"UnityEngine.Quaternion",
		};

		static HashSet<String> whiteListField = new HashSet<String>(){
			"UnityEngine.Vector3.x",
			"UnityEngine.Vector3.y",
			"UnityEngine.Vector3.z",
			"UnityEngine.Quaternion.x",
			"UnityEngine.Quaternion.y",
			"UnityEngine.Quaternion.z",
			"UnityEngine.Quaternion.w",
			"TestCilbox.TestUtil.StaticFloat",
			"UnityEngine.Component.gameObject",
			"UnityEngine.Behaviour.enabled",
		};

		static public HashSet<String> GetWhiteListTypes() { return whiteListType; }

		override public bool CheckTypeAllowed( Type sType )
		{
			if (sType.IsGenericType && !sType.IsGenericTypeDefinition) sType = sType.GetGenericTypeDefinition();
			string typeName = GetSanitizedTypeName(sType);
			return whiteListType.Contains(typeName);
		}

		public override bool CheckFieldAllowed(Type sType, string sFieldName)
		{
			if (sType.IsGenericType && !sType.IsGenericTypeDefinition) sType = sType.GetGenericTypeDefinition();
			string typeName = GetSanitizedTypeName(sType);
			return whiteListField.Contains(typeName + "." + sFieldName);
		}

		override public bool CheckMethodAllowed( out MethodInfo mi, Type declaringType, String name, SerializedTypeDescriptor [] parametersIn, SerializedTypeDescriptor [] genericArgumentsIn, String fullSignature )
		{
			mi = null;

			// You're allowed to get access to the constructor, nothing else.
			if( declaringType == typeof(UnityEngine.MonoBehaviour) && name != ".ctor" ) return false;
			//if( declaringType == typeof(UnityEngine.Events.UnityAction) && name != ".ctor" ) return false;
			if( name.Contains( "Invoke" ) ) return false;
			return true;
		}

        public override bool GetTypeOverride(string sType, out Type t)
        {
			t = null;
            return false;
        }
	}


	public static class Validator
	{
		private static bool bDidFail = false;
		public static bool DidFail() { return bDidFail; }
		private static int numValidationErrors = 0;
		public static int NumValidationErrors() { return numValidationErrors; }
		public static Dictionary< String, String > TestOutput = new Dictionary< String, String >();
		public static Dictionary<String, int> TestCounters = new Dictionary<String, int>();
		public static List< String > EventLog = new List< String >();
		public static void Log( String entry ) { EventLog.Add( entry ); }
		public static void Set( String key, String val ) { TestOutput[key] = val; }
		public static String Get( String key ) { String ret = null; TestOutput.TryGetValue( key, out ret ); return ret; }
		public static void AddCount( String key )
		{
			int cur = 0;
			TestCounters.TryGetValue( key, out cur );
			cur += 1;
			TestCounters[key] = cur;
		}
		public static int GetCount( String key )
		{
			int cur = 0;
			TestCounters.TryGetValue( key, out cur );
			return cur;
		}
		public static bool Validate( String key, String comp )
		{
			String val;
			if( TestOutput.TryGetValue( key, out val ) )
			{
				if( val == comp )
				{
					Console.WriteLine( $"✅ {key} = {val} " );
					return true;
				}
				Console.WriteLine( $"❌ {key} = {val} != {comp}" );
			}
			else
			{
				Console.WriteLine( $"❌ {key} is unset (Expected {comp})" );
			}
			bDidFail = true;
			numValidationErrors++;
			return false;
		}
		public static bool ValidateCount( String key, int comp )
		{
			int val = GetCount( key );
			if( val == comp )
			{
				Console.WriteLine( $"✅ {key} count = {val} " );
				return true;
			}
			Console.WriteLine( $"❌ {key} count = {val} != {comp}" );
			bDidFail = true;
			numValidationErrors++;
			return false;
		}

		public static bool ValidatePositiveLong( String key )
		{
			string val;
			if( TestOutput.TryGetValue( key, out val ) &&
				long.TryParse( val, out long parsed ) &&
				parsed > 0 )
			{
				Console.WriteLine( $"✅ {key} = {parsed} (> 0)" );
				return true;
			}

			Console.WriteLine( $"❌ {key} is unset or not > 0" );
			bDidFail = true;
			numValidationErrors++;
			return false;
		}
	}


	public class DisposeTester : IDisposable
	{
		public DisposeTester()
		{
			Validator.Set( "Dispose", "not disposed" );
		}

		public void Dispose()
		{
			Validator.Set("Dispose", "disposed" );
		}
	}


	public class Outer<T>
	{
		public class Middle<U, V>
		{
			public class Inner<W>
			{
				public string GetTypeNames()
				{
					return typeof(T).Name + ", " + typeof(U).Name + ", " + typeof(V).Name + ", " + typeof(W).Name;
				}
			}
		}
	}


	public enum TestEnum
	{
		FirstValue,
		SecondValue,
		ThirdValue = 30,
	}


	public class TestUtil
	{
		public static float StaticFloat = 5.0f;

		public static void Increment(ref float val) { val += 1.0f; }

		public static bool TestEnumNativeEquals(TestEnum a, TestEnum b)
		{
			return a == b;
		}

		public static void GetOutVec3(out Vector3 v)
		{
			v = new Vector3(12, 8, 0);
		}

		public static void GetOutInt(out int i)
		{
			i = 42;
		}

		public static int CallFunc0( Func<int> f ) { return f(); }
		public static int CallFunc1( Func<int,int> f, int a ) { return f( a ); }
		public static string CallFunc2( Func<int,int,string> f, int a, int b ) { return f( a, b ); }
		public static float CallFunc3( Func<int,int,int,float> f, int a, int b, int c ) { return f( a, b, c ); }
		public static int CallFunc4( Func<int,int,int,int,int> f, int a, int b, int c, int d ) { return f( a, b, c, d ); }
		public static bool CallPredicate( Predicate<int> p, int a ) { return p( a ); }
		public static int CallComparison( Comparison<int> c, int a, int b ) { return c( a, b ); }
		public static TestEnum CallFuncEnum( Func<int,TestEnum> f, int a ) { return f( a ); }
		public static string CallFuncNull( Func<int,string> f, int a ) { return f( a ); }
		public static void CallAction( Action<int> a, int v ) { a( v ); }

		// Lets interpreted code stand in for Instantiate()/AddComponent() during the lifecycle tests.
		public static Action<int> SpawnHook;
		public static void SimulateInstantiate( int id ) { SpawnHook?.Invoke( id ); }
	}


	// Exercises the virtual Awake/OnEnable/Start lifecycle. The mock has no Unity message loop, so the native
	// messages Unity would send (Awake, OnEnable, Start, OnDisable, OnDestroy) are delivered by hand in Unity's order.
	public static class LifecycleTest
	{
		static readonly Dictionary<string, GameObject> gos = new Dictionary<string, GameObject>();
		static readonly Dictionary<string, CilboxProxy> proxies = new Dictionary<string, CilboxProxy>();
		static readonly List<string> tags = new List<string>();

		static void Make<T>( string tag, bool active = true ) where T : Component, new()
		{
			GameObject go = new GameObject( "Lifecycle" + tag );
			go.activeInHierarchy = active;
			go.CreateComponent<T>();
			gos[tag] = go;
			tags.Add( tag );
		}

		// Must run before the scene is postprocessed.
		public static void CreateObjects()
		{
			Make<LifecycleProbeA>( "A" );
			Make<LifecycleProbeB>( "B" );
			Make<LifecycleProbeFault>( "F" );
			Make<LifecycleSpawnerAwake>( "S1" );
			Make<LifecycleSpawnerStart>( "S2" );
			Make<LifecycleProbeD>( "D" );
			Make<LifecycleProbeE>( "E" );
			Make<LifecycleProbeThrowOnDestroy>( "TD" );
			Make<LifecycleProbeI>( "I", false );
			Make<LifecycleProbeI2>( "I2", false );
			Make<LifecycleProbeL1>( "L1" );
			Make<LifecycleProbeL2>( "L2" );
			Make<LifecycleProbeZ>( "Z" );
		}

		static void Native( CilboxProxy p, string message )
		{
			p.GetType().GetMethod( message, BindingFlags.Instance | BindingFlags.NonPublic, Type.EmptyTypes ).Invoke( p, new object[0] );
		}

		static int Count( string entry ) { return Validator.EventLog.FindAll( e => e == entry ).Count; }
		static int Index( string entry ) { return Validator.EventLog.IndexOf( entry ); }

		static void Expect( string key, bool condition )
		{
			Validator.Set( key, condition.ToString() );
			Validator.Validate( key, "True" );
		}

		static void ExpectCount( string entry, int count )
		{
			string key = "Lifecycle Count " + entry;
			Validator.Set( key, Count( entry ).ToString() );
			Validator.Validate( key, count.ToString() );
		}

		static void ExpectOrder( string label, params string[] entries )
		{
			bool ok = true;
			for( int i = 0; i < entries.Length; i++ )
			{
				ok &= Index( entries[i] ) >= 0;
				if( i > 0 ) ok &= Index( entries[i - 1] ) < Index( entries[i] );
			}
			Expect( "Lifecycle Order " + label, ok );
		}

		// Delivers what Unity does when a GameObject first becomes active: Awake then OnEnable (the latter only if enabled).
		static void NativeLoad( CilboxProxy p )
		{
			if( !p.gameObject.activeInHierarchy ) return;
			Native( p, "Awake" );
			if( p.enabled ) Native( p, "OnEnable" );
		}

		// Delivers the state Unity would be in at scene load, before the Cilbox's own Start.
		public static void PreBoot( Cilbox.Cilbox cb )
		{
			foreach( string tag in tags )
				proxies[tag] = gos[tag].GetComponents<CilboxProxy>()[0];

			// D starts disabled in the scene. L1 and L2 stand in for objects that don't exist yet.
			// Z exists but has not been awoken by Unity yet.
			proxies["D"].enabled = false;
			foreach( string tag in new[] { "L1", "L2", "Z" } )
				cb.UnregisterProxy( proxies[tag] );

			foreach( string tag in tags )
			{
				if( tag == "L1" || tag == "L2" || tag == "Z" ) continue;
				NativeLoad( proxies[tag] );
			}

			// E is enabled at load, then disabled before the Cilbox boots.
			proxies["E"].enabled = false;
			Native( proxies["E"], "OnDisable" );

			// A native Start landing before the Cilbox's Start must not run interpreted code.
			Native( proxies["A"], "Start" );

			Expect( "Lifecycle Nothing Runs Before Boot", Validator.EventLog.Count == 0 && !cb.DidBoot );

			TestUtil.SpawnHook = id => NativeLoad( proxies[id == 1 ? "L1" : "L2"] );
		}

		public static void Boot( Cilbox.Cilbox cb )
		{
			cb.DoCilboxBoot();

			// Unity delivers the remaining native Starts afterwards, to components that are active and enabled.
			foreach( string tag in tags )
			{
				CilboxProxy p = proxies[tag];
				if( tag != "Z" && p.gameObject.activeInHierarchy && p.enabled ) Native( p, "Start" );
			}

			Expect( "Lifecycle Did Boot", cb.DidBoot );

			string[] booted = { "A", "B", "S1", "S2", "TD" };
			string[] awoken = { "A", "B", "F", "S1", "S2", "D", "E", "TD" };

			foreach( string tag in awoken ) ExpectCount( tag + ".Awake", 1 );
			foreach( string tag in booted )
			{
				ExpectCount( tag + ".OnEnable", 1 );
				ExpectCount( tag + ".Start", 1 );
				ExpectOrder( tag + " Awake OnEnable Start", tag + ".Awake", tag + ".OnEnable", tag + ".Start" );
			}

			// As in Unity, each component's OnEnable follows its own Awake directly (S1 spawns L1 in between),
			// and every Awake and OnEnable precedes every Start.
			foreach( string tag in new[] { "A", "B", "S2", "TD" } )
				Expect( "Lifecycle " + tag + " OnEnable Follows Awake", Index( tag + ".OnEnable" ) == Index( tag + ".Awake" ) + 1 );
			Expect( "Lifecycle S1 OnEnable Follows Awake And Spawn", Index( "S1.OnEnable" ) == Index( "L1.OnEnable" ) + 1 );
			int lastAwakeOrEnable = -1, firstStart = int.MaxValue;
			foreach( string tag in awoken ) lastAwakeOrEnable = Math.Max( lastAwakeOrEnable, Index( tag + ".Awake" ) );
			foreach( string tag in booted )
			{
				lastAwakeOrEnable = Math.Max( lastAwakeOrEnable, Index( tag + ".OnEnable" ) );
				firstStart = Math.Min( firstStart, Index( tag + ".Start" ) );
			}
			Expect( "Lifecycle All Awake And OnEnable Before Any Start", lastAwakeOrEnable < firstStart );

			// Disabled and inactive components stay out of the phases they don't qualify for.
			ExpectCount( "D.OnEnable", 0 );
			ExpectCount( "D.Start", 0 );
			ExpectCount( "E.OnEnable", 0 );
			ExpectCount( "E.OnDisable", 0 );
			ExpectCount( "E.Start", 0 );
			foreach( string tag in new[] { "I", "I2" } )
			{
				ExpectCount( tag + ".Awake", 0 );
				ExpectCount( tag + ".OnEnable", 0 );
				ExpectCount( tag + ".Start", 0 );
			}

			// Components created by interpreted code mid-boot get Awake and OnEnable immediately, like Instantiate,
			// and their Start from the native Start that follows.
			foreach( string tag in new[] { "L1", "L2" } )
			{
				ExpectCount( tag + ".Awake", 1 );
				ExpectCount( tag + ".OnEnable", 1 );
				ExpectCount( tag + ".Start", 1 );
			}
			Expect( "Lifecycle L1 Spawned Straight After S1 Awake",
				Index( "L1.Awake" ) == Index( "S1.Awake" ) + 1 && Index( "L1.OnEnable" ) == Index( "S1.Awake" ) + 2 );
			Expect( "Lifecycle L2 Spawned Straight After S2 Start",
				Index( "L2.Awake" ) == Index( "S2.Start" ) + 1 && Index( "L2.OnEnable" ) == Index( "S2.Start" ) + 2 );
			ExpectOrder( "L1", "L1.Awake", "L1.OnEnable", "L1.Start" );
			ExpectOrder( "L2", "L2.Awake", "L2.OnEnable", "L2.Start" );

			// A fault in one component's Awake disables only that component and doesn't stop the boot.
			ExpectCount( "F.OnEnable", 0 );
			ExpectCount( "F.Start", 0 );
			Expect( "Lifecycle Fault Disabled Only Faulting Proxy", proxies["F"].disabled && !proxies["A"].disabled && !proxies["S2"].disabled );
			Expect( "Lifecycle Fault Did Not Disable Box", !cb.disabled );

			int logged = Validator.EventLog.Count;
			cb.DoCilboxBoot();
			Expect( "Lifecycle Second Boot Is A No-op", Validator.EventLog.Count == logged );
		}

		// Runs after Boot, with the Cilbox already running.
		public static void PostBoot( Cilbox.Cilbox cb )
		{
			// A component disabled at load and enabled later: OnEnable then Start, once. Its Awake already ran.
			proxies["D"].enabled = true;
			Native( proxies["D"], "OnEnable" );
			Native( proxies["D"], "Start" );
			ExpectCount( "D.Awake", 1 );
			ExpectCount( "D.OnEnable", 1 );
			ExpectCount( "D.Start", 1 );
			ExpectOrder( "D", "D.Awake", "D.OnEnable", "D.Start" );

			// OnDisable before the interpreted OnEnable ran was skipped above, and enabling later still works.
			proxies["E"].enabled = true;
			Native( proxies["E"], "OnEnable" );
			Native( proxies["E"], "Start" );
			ExpectCount( "E.OnEnable", 1 );
			ExpectCount( "E.Start", 1 );
			ExpectOrder( "E", "E.Awake", "E.OnEnable", "E.Start" );

			// An inactive object that is registered but only becomes active after boot runs the full lifecycle then.
			gos["I"].activeInHierarchy = true;
			NativeLoad( proxies["I"] );
			Native( proxies["I"], "Start" );
			ExpectCount( "I.Awake", 1 );
			ExpectCount( "I.OnEnable", 1 );
			ExpectCount( "I.Start", 1 );
			ExpectOrder( "I", "I.Awake", "I.OnEnable", "I.Start" );

			// A proxy can be loaded early (e.g. through a field reference) before its Awake. Unity always sends Awake
			// before OnEnable and Start, so interpreted OnEnable and Start wait for the interpreted Awake.
			proxies["Z"].RuntimeProxyLoad();
			Native( proxies["Z"], "OnEnable" );
			Native( proxies["Z"], "Start" );
			ExpectCount( "Z.Awake", 0 );
			ExpectCount( "Z.OnEnable", 0 );
			ExpectCount( "Z.Start", 0 );
			NativeLoad( proxies["Z"] );
			Native( proxies["Z"], "Start" );
			ExpectCount( "Z.Awake", 1 );
			ExpectCount( "Z.OnEnable", 1 );
			ExpectCount( "Z.Start", 1 );
			ExpectOrder( "Z", "Z.Awake", "Z.OnEnable", "Z.Start" );

			// Unity never sends OnDisable or OnDestroy to a component that hasn't been awoken, so neither is interpreted.
			// The proxy is still unregistered.
			int count = cb.ProxyCount;
			Native( proxies["I2"], "OnDisable" );
			Native( proxies["I2"], "OnDestroy" );
			ExpectCount( "I2.OnDisable", 0 );
			ExpectCount( "I2.OnDestroy", 0 );
			Expect( "Lifecycle Unawoken Proxy Unregistered On Destroy", cb.ProxyCount == count - 1 );

			// OnDisable pairs with OnEnable, once per enable.
			Native( proxies["A"], "OnDisable" );
			Native( proxies["A"], "OnDisable" );
			ExpectCount( "A.OnDisable", 1 );
			Native( proxies["A"], "OnEnable" );
			Native( proxies["A"], "Start" );
			ExpectCount( "A.OnEnable", 2 );
			ExpectCount( "A.Start", 1 );
			Native( proxies["A"], "OnDisable" );
			ExpectCount( "A.OnDisable", 2 );

			count = cb.ProxyCount;
			Native( proxies["A"], "OnDestroy" );
			ExpectCount( "A.OnDestroy", 1 );
			Expect( "Lifecycle Destroyed Proxy Unregistered", cb.ProxyCount == count - 1 );

			// Unregistering must happen even when the interpreted OnDestroy throws.
			count = cb.ProxyCount;
			bool threw = false;
			try { Native( proxies["TD"], "OnDestroy" ); }
			catch( TargetInvocationException ) { threw = true; }
			ExpectCount( "TD.OnDestroy", 1 );
			Expect( "Lifecycle OnDestroy Fault Propagated", threw );
			Expect( "Lifecycle Faulting Destroy Still Unregistered", cb.ProxyCount == count - 1 );

			// Registering again is harmless and doesn't re-run anything.
			count = cb.ProxyCount;
			int logged = Validator.EventLog.Count;
			cb.RegisterProxy( proxies["B"] );
			Expect( "Lifecycle Duplicate Register Ignored", cb.ProxyCount == count && Validator.EventLog.Count == logged );

			// Registration and removal stay cheap with very large numbers of proxies.
			const int bulk = 100000;
			CilboxProxy[] dummies = new CilboxProxy[bulk];
			System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
			for( int i = 0; i < bulk; i++ )
			{
				dummies[i] = new CilboxProxy();
				cb.RegisterProxy( dummies[i] );
			}
			Expect( "Lifecycle Bulk Register Count", cb.ProxyCount == count + bulk );
			for( int i = bulk - 1; i >= 0; i-- )
				cb.UnregisterProxy( dummies[i] );
			cb.UnregisterProxy( dummies[0] );
			sw.Stop();
			Expect( "Lifecycle Bulk Unregister Count", cb.ProxyCount == count );
			Expect( "Lifecycle Bulk Is Fast", sw.ElapsedMilliseconds < 5000 );
		}
	}


	public class Program
	{
		private const long PerfTimeoutUs = 120000000;

		private static void InvokeProxyMethod(Cilbox.CilboxProxy proxy, string methodName)
		{
			proxy.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic, Type.EmptyTypes).Invoke(proxy, new object[0]);
		}

		private static object GetProxyFieldObject(Cilbox.CilboxProxy proxy, string fieldName)
		{
			for( int i = 0; i < proxy.cls.instanceFieldNames.Length; i++ )
			{
				if( proxy.cls.instanceFieldNames[i] == fieldName )
				{
					return proxy.fields[i].o;
				}
			}

			throw new InvalidOperationException($"Field {fieldName} was not found on proxy class {proxy.className}.");
		}

		private static void PrintPerfSummary()
		{
			string rootClass = PerfRootBehaviour.ClassName;
			string peerClass = PerfPeerBehaviour.ClassName;
			Console.WriteLine($"PERF class={rootClass} total_us={Validator.Get($"Perf.{rootClass}.TotalUs")}");
			Console.WriteLine($"PERF class={peerClass} total_us={Validator.Get($"Perf.{peerClass}.TotalUs")}");

			string[] taskKeys = new string[]
			{
				$"Perf.{rootClass}.RecursiveUs",
				$"Perf.{rootClass}.FourierUs",
				$"Perf.{rootClass}.TrigUs",
				$"Perf.{rootClass}.MatrixUs",
				$"Perf.{rootClass}.PeerCallsUs",
			};
			foreach( string key in taskKeys )
			{
				Console.WriteLine($"PERF metric={key} value={Validator.Get(key)}");
			}
		}

		private static void RunPerfSuite(Cilbox.Cilbox cb, Cilbox.CilboxProxy perfRootProxy, Cilbox.CilboxProxy perfPeerProxy)
		{
			cb.disabled = false;
			cb.timeoutLengthUs = PerfTimeoutUs;

			Validator.Set("PerfRunStatus", "failed");
			InvokeProxyMethod(perfPeerProxy, "Awake");
			InvokeProxyMethod(perfPeerProxy, "Start");
			InvokeProxyMethod(perfRootProxy, "Awake");
			InvokeProxyMethod(perfRootProxy, "Start");
			Validator.Set("PerfRunStatus", "complete");

			string rootClass = PerfRootBehaviour.ClassName;
			string peerClass = PerfPeerBehaviour.ClassName;
			Validator.Validate("PerfRunStatus", "complete");
			Validator.ValidatePositiveLong($"Perf.{rootClass}.RecursiveUs");
			Validator.ValidatePositiveLong($"Perf.{rootClass}.FourierUs");
			Validator.ValidatePositiveLong($"Perf.{rootClass}.TrigUs");
			Validator.ValidatePositiveLong($"Perf.{rootClass}.MatrixUs");
			Validator.ValidatePositiveLong($"Perf.{rootClass}.PeerCallsUs");
			Validator.ValidatePositiveLong($"Perf.{rootClass}.TotalUs");
			Validator.ValidatePositiveLong($"Perf.{peerClass}.TotalUs");

			PrintPerfSummary();
		}

		public static int Main(string[] args)
		{
			Console.OutputEncoding = System.Text.Encoding.UTF8;
			bool runPerf = false;
			foreach( string arg in args )
			{
				if( arg == "--perf" )
				{
					runPerf = true;
					break;
				}
			}

			Cilbox.Cilbox.OnCilboxDisabled += (Cilbox.Cilbox box, string reason) =>
			{
				Validator.AddCount($"CilboxDisabled_{box.GetType().FullName}");
			};

			ValidateNegativeFieldsObjectIndex();
			ValidateTimeoutStrikes();

			GameObject go = new GameObject("MyObjectToProxy");
			TestCilboxBehaviour b = go.CreateComponent<TestCilboxBehaviour>();

			GameObject go2 = new GameObject("MyObjectToProxy2");
			TestCilboxBehaviour2 b2 = go.CreateComponent<TestCilboxBehaviour2>();

			b.behaviour2 = b2;
			b2.pubsettee = 12345;

			GameObject cycleRootGo = new GameObject("CycleRootToProxy");
			CycleRootBehaviour cycleRoot = cycleRootGo.CreateComponent<CycleRootBehaviour>();
			GameObject cycleChildGo = new GameObject("CycleChildToProxy");
			CycleChildBehaviour cycleChild = cycleChildGo.CreateComponent<CycleChildBehaviour>();
			cycleRoot.child = cycleChild;
			cycleChild.root = cycleRoot;

			GameObject virtualGo = new GameObject("VirtualDispatchToProxy");
			VirtualDispatchDerived virtualDerived = virtualGo.CreateComponent<VirtualDispatchDerived>();

			GameObject perfRootGo = null;
			GameObject perfPeerGo = null;
			if( runPerf )
			{
				perfRootGo = new GameObject("PerfRootToProxy");
				perfPeerGo = new GameObject("PerfPeerToProxy");
				PerfRootBehaviour perfRoot = perfRootGo.CreateComponent<PerfRootBehaviour>();
				PerfPeerBehaviour perfPeer = perfPeerGo.CreateComponent<PerfPeerBehaviour>();
				perfRoot.peer = perfPeer;
			}

			GameObject inheritGo = new GameObject("InheritFieldToProxy");
			InheritFieldDerived inheritDerived = inheritGo.CreateComponent<InheritFieldDerived>();

			GameObject secFieldGo = new GameObject("SecFieldDerivedToProxy");
			SecFieldDerived secFieldDerived = secFieldGo.CreateComponent<SecFieldDerived>();

			GameObject getCompRowGo = new GameObject("GetComponentRowToProxy");
			GetComponentRow getCompRow = getCompRowGo.CreateComponent<GetComponentRow>();
			GameObject getCompDriverGo = new GameObject("GetComponentDriverToProxy");
			GetComponentDriver getCompDriver = getCompDriverGo.CreateComponent<GetComponentDriver>();
			getCompDriver.rowHolder = getCompRowGo;

			GameObject secInheritsGo = new GameObject("SecInheritsProhibitedToProxy");
			SecInheritsProhibited secInherits = secInheritsGo.CreateComponent<SecInheritsProhibited>();

			GameObject isoFaultGo = new GameObject("IsolationFaultToProxy");
			IsolationFaultBehaviour isoFault = isoFaultGo.CreateComponent<IsolationFaultBehaviour>();
			IsolationSiblingBehaviour isoSibling = isoFaultGo.CreateComponent<IsolationSiblingBehaviour>();
			GameObject isoSurvivorGo = new GameObject("IsolationSurvivorToProxy");
			IsolationSurvivorBehaviour isoSurvivor = isoSurvivorGo.CreateComponent<IsolationSurvivorBehaviour>();
			isoSurvivor.target = isoFault;

			LifecycleTest.CreateObjects();

			GameObject cbobj = new GameObject("BasicCilbox");
			Cilbox.Cilbox cb = cbobj.AddComponent<CilboxTester>();
			cb.exportDebuggingData = true;

			// let the CI take its time running Start()
			cb.timeoutLengthUs = 200000; // 200ms
			Cilbox.CilboxScenePostprocessor.OnPostprocessScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene() );
			Application.CallBeforeRender();

			Thread.Sleep(50); // Give assembly time to write out.

			Cilbox.CilboxProxy proxy = go.GetComponents<Cilbox.CilboxProxy>()[0];
			Cilbox.CilboxProxy cycleRootProxy = cycleRootGo.GetComponents<Cilbox.CilboxProxy>()[0];
			Cilbox.CilboxProxy cycleChildProxy = cycleChildGo.GetComponents<Cilbox.CilboxProxy>()[0];
			Cilbox.CilboxProxy perfRootProxy = null;
			Cilbox.CilboxProxy perfPeerProxy = null;
			if( runPerf )
			{
				perfRootProxy = perfRootGo.GetComponents<Cilbox.CilboxProxy>()[0];
				perfPeerProxy = perfPeerGo.GetComponents<Cilbox.CilboxProxy>()[0];
			}

			LifecycleTest.PreBoot( cb );

			// The perf behaviours now run their Awake/Start during the Cilbox boot, so they need the long timeout up front.
			if( runPerf ) cb.timeoutLengthUs = PerfTimeoutUs;

			try
			{
				LifecycleTest.Boot( cb );
				LifecycleTest.PostBoot( cb );
				cycleRootProxy.RuntimeProxyLoad();
				Cilbox.CilboxProxy cycleRootChildField = (Cilbox.CilboxProxy)GetProxyFieldObject(cycleRootProxy, "child");
				Cilbox.CilboxProxy cycleChildRootField = (Cilbox.CilboxProxy)GetProxyFieldObject(cycleChildProxy, "root");
				Validator.Set( "Cycle Root Load Completed", (cycleRootProxy.fields != null).ToString() );
				Validator.Set( "Cycle Child Load Completed", (cycleChildProxy.fields != null).ToString() );
				Validator.Set( "Cycle Root Has Child", (cycleRootChildField != null).ToString() );
				Validator.Set( "Cycle Child Has Root", (cycleChildRootField != null).ToString() );
				Validator.Set( "Cycle Child BackRef Same", (ReferenceEquals(cycleRootChildField, cycleChildProxy) && ReferenceEquals(cycleChildRootField, cycleRootProxy)).ToString() );
				Validator.Validate( "Start Test", "OK" );
				Validator.Validate( "Start Marks", "I" );
				Validator.Validate( "Arithmatic Test", "15" );
				Validator.Validate( "Cycle Root Load Completed", "True" );
				Validator.Validate( "Cycle Child Load Completed", "True" );
				Validator.Validate( "Cycle Root Has Child", "True" );
				Validator.Validate( "Cycle Child Has Root", "True" );
				Validator.Validate( "Cycle Child BackRef Same", "True" );
				Validator.Validate( "Negative fieldsObjects index", "ignored" );

				Validator.Validate( "private instance filed", "555");
				Validator.Validate( "public instance field", "556" );
				Validator.Validate( "private static field", "557" );
				Validator.Validate( "private static field x2", "1114" );
				Validator.Validate( "public static field", "558" );

				Validator.Validate( "Method Called On Peer", "OK" );
				Validator.Validate( "Public Field Change In Editor", "12345" );

				Validator.Validate( "recursive function", "511" );
				Validator.Validate( "string concatenation", "it works" );
				Validator.Validate( "OverloadEcho int", "int:42" );
				Validator.Validate( "OverloadEcho string", "string:forty-two" );
				Validator.Validate( "MathF.Sin", "-0.058374193" );

				proxy.GetType().GetMethod("LateUpdate",BindingFlags.Instance|BindingFlags.NonPublic,Type.EmptyTypes).Invoke( proxy, new object[0] );
				Validator.Validate( "LateUpdate", "called" );
				proxy.GetType().GetMethod("OnRenderObject",BindingFlags.Instance|BindingFlags.NonPublic,Type.EmptyTypes).Invoke( proxy, new object[0] );
				Validator.Validate( "OnRenderObject", "called" );
				proxy.GetType().GetMethod("OnWillRenderObject",BindingFlags.Instance|BindingFlags.NonPublic,Type.EmptyTypes).Invoke( proxy, new object[0] );
				Validator.Validate( "OnWillRenderObject", "called" );

				// Make sure CI can fail.
				//Validator.Validate( "Test Fail Check", "This will fail" );
			}
			catch( Exception e )
			{
				Validator.Validate( e.ToString(), "Should be no error." );
			}

			try
			{
				// Ensure 50ms timeout for the Update test.
				cb.timeoutLengthUs = 50000; // 50ms
				// In case assembly is still being generated.
				proxy.GetType().GetMethod("Update",BindingFlags.Instance|BindingFlags.NonPublic,Type.EmptyTypes).Invoke( proxy, new object[0] );
			} catch( TargetInvocationException e )
			{
				if (e.InnerException is not CilboxInterpreterTimeoutException)
				{
					throw;
				}
				Debug.Log( e.ToString().Length.ToString() );
				Validator.Set( "Overtime Exception", "Thrown" );
			}
			Validator.Validate( "Overtime Exception", "Thrown" );
			Validator.Validate( "Overtime", "timed out" );
			Validator.Validate( "Update", "called" );

			Validator.Set( "Execution after timeout", "disabled" );
			proxy.GetType().GetMethod("FixedUpdate",BindingFlags.Instance|BindingFlags.NonPublic,Type.EmptyTypes).Invoke( proxy, new object[0] );
			Validator.Validate( "Execution after timeout", "disabled" );

			Validator.Set( "Proxy Disabled After Timeout", proxy.disabled.ToString() );
			cb.disabled = false;
			proxy.GetType().GetMethod("FixedUpdate",BindingFlags.Instance|BindingFlags.NonPublic,Type.EmptyTypes).Invoke( proxy, new object[0] );

			cb.timeoutLengthUs = 3000000; // should be over max
			Validator.Set("Real timeoutLengthUs", cb.timeoutLengthUs.ToString() );
			Validator.Validate("Real timeoutLengthUs", cb.MaxTimeoutLengthUs.ToString() );

			Validator.Validate( "Proxy Disabled After Timeout", "True" );
			Validator.Validate( "Execution after timeout", "disabled" );

			Validator.Validate("Dispose", "disposed" );
			Validator.Validate("TryFinally", "finally");
			Validator.Validate("TryFinally2", "finally");
			Validator.Validate("Exited Dispose Tester", "yes" );
			Validator.Validate("TryCatch", "caught" );
			Validator.ValidateCount("TryFinally", 1 );
			Validator.ValidateCount("TryFinally2", 1 );

			Validator.Validate("TryFinally3", "finally");
			Validator.ValidateCount("TryFinally3", 1 );
			Validator.Validate("NullReferenceException", "caught1" );
			Validator.Validate("NullRefUnreachable", "didn't reach");
			Validator.Validate("TryFinallyNestedTest1", "finally");
			Validator.Validate("TryFinallyNestedTest2", "bottom");
			Validator.ValidateCount("TryFinallyNestedTest1", 1);
			Validator.Validate("DivideByZeroException", "caught");

			Validator.Validate("JoinFloatArrayResized", "1.5, 2.5, 3.5, 4.5");
			Validator.Validate("DictionaryKeys", "key1, key2");
			Validator.Validate("ComplexGenericType", "String, Int32, Boolean, Char");

			Validator.Validate("TestVec.x", "12");
			Validator.Validate("TestVec.y", "8");
			Validator.Validate("New myInt", "42");
			Validator.Validate("New testVec.y", "42");
			Validator.Validate("FieldAccessNullRef", "caught");
			Validator.Validate("ReadInt_1", "14");
			Validator.Validate("ReadFloat_1", "8");
			Validator.Validate("WriteInt_1", "42");
			Validator.Validate("WriteFloat_1", "42");

			Validator.Validate("NegativeIndexAccess", "caught");
			Validator.Validate("PositiveIndexAccess", "caught");
			Validator.Validate("NativeParseException", "caught");

			Validator.Validate("StfldNullRef", "caught");
			Validator.Validate("LdfldaNullRef", "caught");

			// ldind/stind byte (ldind.u1 / stind.i1)
			Validator.Validate("ReadByte_1", "200");
			Validator.Validate("WriteByte_1", "42");
			Validator.Validate("New myByte", "42");

			// ldind/stind short (ldind.i2 / stind.i2)
			Validator.Validate("ReadShort_1", "1234");
			Validator.Validate("WriteShort_1", "99");
			Validator.Validate("New myShort", "99");

			// ldind/stind long (ldind.i8 / stind.i8)
			Validator.Validate("ReadLong_1", "9876543210");
			Validator.Validate("WriteLong_1", "42");
			Validator.Validate("New myLong", "42");

			// ldind/stind double (ldind.r8 / stind.r8)
			Validator.Validate("ReadDouble_1", "3.14");
			Validator.Validate("WriteDouble_1", "2.718");
			Validator.Validate("New myDouble", "2.718");

			// ldind/stind ref (ldind.ref / stind.ref)
			Validator.Validate("ReadString_1", "hello");
			Validator.Validate("WriteString_1", "world");
			Validator.Validate("New myString", "world");

			// ldind.ref / stind.ref for Cilboxable type
			Validator.Validate("ReadCilboxable", "12345");
			Validator.Validate("WriteCilboxable", "12345");
			Validator.Validate("RefCilboxable Same", "True");

			Validator.Validate("NativeRefMethodCall", "11");

			Validator.Validate("Vector3CheckThis", "OK");

			// MyEnum (Cilboxable enum) constants and field tests
			Validator.Validate("MyEnum.Value1", "Value1");
			Validator.Validate("MyEnum.Value2", "Value2");
			Validator.Validate("MyEnum.Value3", "Value3");
			Validator.Validate("(int)MyEnum.Value1", "0");
			Validator.Validate("(int)MyEnum.Value2", "1");
			Validator.Validate("(int)MyEnum.Value3", "30");
			Validator.Validate("MyEnum Field", "Value2");
			Validator.Validate("(int)MyEnum Field", "1");
			Validator.Validate("MyEnum Field == Value1", "False");
			Validator.Validate("MyEnum Field == Value2", "True");
			Validator.Validate("MyEnum Field == Value3", "False");
			Validator.Validate("(int)MyEnum Field == Value1", "False");
			Validator.Validate("(int)MyEnum Field == Value2", "True");
			Validator.Validate("(int)MyEnum Field == Value3", "False");

			// TestEnum (non-Cilboxable enum) constants and field tests
			Validator.Validate("TestEnum.FirstValue", "FirstValue");
			Validator.Validate("TestEnum.SecondValue", "SecondValue");
			Validator.Validate("TestEnum.ThirdValue", "ThirdValue");
			Validator.Validate("(int)TestEnum.FirstValue", "0");
			Validator.Validate("(int)TestEnum.SecondValue", "1");
			Validator.Validate("(int)TestEnum.ThirdValue", "30");
			Validator.Validate("TestEnum Field", "SecondValue");
			Validator.Validate("(int)TestEnum Field", "1");
			Validator.Validate("TestEnum Field == FirstValue", "False");
			Validator.Validate("TestEnum Field == SecondValue", "True");
			Validator.Validate("TestEnum Field == ThirdValue", "False");
			Validator.Validate("(int)TestEnum Field == FirstValue", "False");
			Validator.Validate("(int)TestEnum Field == SecondValue", "True");
			Validator.Validate("(int)TestEnum Field == ThirdValue", "False");

			// Native method calls with enum parameters
			Validator.Validate("TestEnumNativeEqualsFirstValue", "False");
			Validator.Validate("TestEnumNativeEqualsSecondValue", "True");
			Validator.Validate("TestEnumNativeEqualsThirdValue", "False");

			// Private nested enum with byte backing type
			Validator.Validate("TestState.Stopped", "Stopped");
			Validator.Validate("TestState.Playing", "Playing");
			Validator.Validate("TestState.Paused", "Paused");
			Validator.Validate("(byte)TestState.Stopped", "0");
			Validator.Validate("(byte)TestState.Playing", "1");
			Validator.Validate("(byte)TestState.Paused", "2");
			Validator.Validate("TestState Field", "Playing");
			Validator.Validate("(byte)TestState Field", "1");
			Validator.Validate("TestState Field == Stopped", "False");
			Validator.Validate("TestState Field == Playing", "True");
			Validator.Validate("TestState Field == Paused", "False");
			Validator.Validate("(byte)TestState Field == Stopped", "False");
			Validator.Validate("(byte)TestState Field == Playing", "True");
			Validator.Validate("(byte)TestState Field == Paused", "False");

			Validator.Validate("TestPayload Field Score", "123");
			Validator.Validate("TestPayload Field Lives", "4");
			Validator.Validate("TestPayload Local Score", "77");
			Validator.Validate("TestPayload Local Lives", "2");
			Validator.Validate("TestPayload Local Score Mutated", "82");
			Validator.Validate("TestPayload Local Lives Mutated", "3");

			// Enum method calls (MyEnum is Cilboxable)
			Validator.ValidateCount("MyEnumMethod", 2);
			Validator.Validate("MyEnumMethod_1", "Value1");
			Validator.Validate("MyEnumMethod_2", "Value2");

			// Enum method calls (TestEnum is non-Cilboxable, ToString shows enum name)
			Validator.ValidateCount("TestEnumMethod", 2);
			Validator.Validate("TestEnumMethod_1", "FirstValue");
			Validator.Validate("TestEnumMethod_2", "SecondValue");

			Validator.ValidateCount("TestStateMethod", 2);
			Validator.Validate("TestStateMethod_1", "Stopped");
			Validator.Validate("TestStateMethod_2", "Playing");
			Validator.Validate("TestPayloadMethod Score", "82");
			Validator.Validate("TestPayloadMethod Lives", "3");

			// MyEnum array (Cilboxable)
			Validator.Validate("MyEnum Array 0", "Value1");
			Validator.Validate("MyEnum Array int value 0", "0");
			Validator.Validate("MyEnum Array 1", "Value2");
			Validator.Validate("MyEnum Array int value 1", "1");
			Validator.Validate("MyEnum Array 2", "Value3");
			Validator.Validate("MyEnum Array int value 2", "30");

			// TestEnum array (non-Cilboxable, ToString shows enum name)
			Validator.Validate("TestEnum Array 0", "FirstValue");
			Validator.Validate("TestEnum Array int value 0", "0");
			Validator.Validate("TestEnum Array 1", "SecondValue");
			Validator.Validate("TestEnum Array int value 1", "1");
			Validator.Validate("TestEnum Array 2", "ThirdValue");
			Validator.Validate("TestEnum Array int value 2", "30");

			Validator.Validate("TestState Array 0", "Stopped");
			Validator.Validate("TestState Array byte value 0", "0");
			Validator.Validate("TestState Array 1", "Playing");
			Validator.Validate("TestState Array byte value 1", "1");
			Validator.Validate("TestState Array 2", "Paused");
			Validator.Validate("TestState Array byte value 2", "2");
			Validator.Validate("TestPayload Array Score 0", "10");
			Validator.Validate("TestPayload Array Lives 0", "1");
			Validator.Validate("TestPayload Array Score 1", "20");
			Validator.Validate("TestPayload Array Lives 1", "3");
			Validator.Validate("TestPayload Array Element Access Score 0", "10");
			Validator.Validate("TestPayload Array Element Access Lives 0", "1");
			Validator.Validate("TestPayload Array Element Access Score 1", "20");
			Validator.Validate("TestPayload Array Element Access Lives 1", "3");
			Validator.Validate("Ushort Array Assigned Length", "3");
			Validator.Validate("Ushort Array Assigned 0", "7");
			Validator.Validate("Ushort Array Assigned 1", "1234");
			Validator.Validate("Ushort Array Assigned 2", "65535");

			Validator.Validate("Ushort Array With Data Length", "3");
			Validator.Validate("Ushort Array With Data 0", "42");
			Validator.Validate("Ushort Array With Data 1", "512");
			Validator.Validate("Ushort Array With Data 2", "60000");

			Validator.Validate("Uint Array Assigned Length", "3");
			Validator.Validate("Uint Array Assigned 0", "7");
			Validator.Validate("Uint Array Assigned 1", "1234");
			Validator.Validate("Uint Array Assigned 2", "4000000000");

			Validator.Validate("Uint Array With Data Length", "3");
			Validator.Validate("Uint Array With Data 0", "42");
			Validator.Validate("Uint Array With Data 1", "512");
			Validator.Validate("Uint Array With Data 2", "3000000000");

			Validator.Validate("Nint Array Assigned Length", "3");
			Validator.Validate("Nint Array Assigned 0", "7");
			Validator.Validate("Nint Array Assigned 1", "1234");
			Validator.Validate("Nint Array Assigned 2", "56789");

			Validator.Validate("Nint Array With Data Length", "3");
			Validator.Validate("Nint Array With Data 0", "42");
			Validator.Validate("Nint Array With Data 1", "512");
			Validator.Validate("Nint Array With Data 2", "9000");

			Validator.Validate("Byte Array Assigned Length", "3");
			Validator.Validate("Byte Array Assigned 0", "7");
			Validator.Validate("Byte Array Assigned 1", "123");
			Validator.Validate("Byte Array Assigned 2", "255");

			Validator.Validate("Byte Array With Data Length", "3");
			Validator.Validate("Byte Array With Data 0", "42");
			Validator.Validate("Byte Array With Data 1", "64");
			Validator.Validate("Byte Array With Data 2", "255");

			Validator.Validate("Float Array Assigned Length", "3");
			Validator.Validate("Float Array Assigned 0", "1.5");
			Validator.Validate("Float Array Assigned 1", "2.25");
			Validator.Validate("Float Array Assigned 2", "3.75");

			Validator.Validate("Float Array With Data Length", "3");
			Validator.Validate("Float Array With Data 0", "4.5");
			Validator.Validate("Float Array With Data 1", "6.25");
			Validator.Validate("Float Array With Data 2", "8.75");

			Validator.Validate("Double Array Assigned Length", "3");
			Validator.Validate("Double Array Assigned 0", "1.5");
			Validator.Validate("Double Array Assigned 1", "2.25");
			Validator.Validate("Double Array Assigned 2", "3.75");

			Validator.Validate("Double Array With Data Length", "3");
			Validator.Validate("Double Array With Data 0", "4.5");
			Validator.Validate("Double Array With Data 1", "6.25");
			Validator.Validate("Double Array With Data 2", "8.75");

			Validator.Validate("Vector2 Array Assigned Length", "2");
			Validator.Validate("Vector2 Array Assigned 0", "<1.5, 2.5>");
			Validator.Validate("Vector2 Array Assigned 1", "<3.25, 4.25>");

			Validator.Validate("Vector2 Array With Data Length", "2");
			Validator.Validate("Vector2 Array With Data 0", "<5.5, 6.5>");
			Validator.Validate("Vector2 Array With Data 1", "<6.25, 7.25>");

			Validator.Validate("Static Readonly Vector2 Array Length", "2");
			Validator.Validate("Static Readonly Vector2 Array 0", "<1, 2>");
			Validator.Validate("Static Readonly Vector2 Array 1", "<3.5, 4.5>");

			Validator.Validate("Object Array Assigned Length", "3");
			Validator.Validate("Object Array Assigned 0", "alpha");
			Validator.Validate("Object Array Assigned 1", "42");
			Validator.Validate("Object Array Assigned 2", "gamma");

			Validator.Validate("Object Array With Data Length", "3");
			Validator.Validate("Object Array With Data 0", "beta");
			Validator.Validate("Object Array With Data 1", "64");
			Validator.Validate("Object Array With Data 2", "delta");

			Validator.Validate("Object Array Element Access With Data 0", "beta");
			Validator.Validate("Object Array Element Access With Data 1", "64");
			Validator.Validate("Object Array Element Access With Data 2", "delta");

			Validator.Validate("Long Array With Data Length", "3");
			Validator.Validate("Long Array With Data 0", "-1");
			Validator.Validate("Long Array With Data 1", "9876543210");
			Validator.Validate("Long Array With Data 2", long.MinValue.ToString());
			Validator.Validate("Long Array Signed Compare", "True");
			Validator.Validate("Long Array Boxed", long.MinValue.ToString());

			Validator.Validate("Ulong Array Assigned 0", ulong.MaxValue.ToString());
			Validator.Validate("Ulong Array Assigned 1", "42");

			Validator.Validate("Long Array Assigned Length", "3");
			Validator.Validate("Long Array Assigned 0", "-1");
			Validator.Validate("Long Array Assigned 1", "9876543210");
			Validator.Validate("Long Array Assigned 2", long.MinValue.ToString());

			Validator.Validate("Char Array With Data Length", "3");
			Validator.Validate("Char Array With Data 0", "a");
			Validator.Validate("Char Array With Data 1", "4660");
			Validator.Validate("Char Array With Data 2", "Z");

			Validator.Validate("String Array Assigned Length", "3");
			Validator.Validate("String Array Assigned 0", "red");
			Validator.Validate("String Array Assigned 1", "green");
			Validator.Validate("String Array Assigned 2", "blue");

			// Boxing enums
			Validator.Validate("Boxed MyEnum", "Value2");
			Validator.Validate("Boxed TestEnum", "SecondValue");

			Validator.Validate("NativeStaticFloat", "5");
			Validator.Validate("NativeStaticFloat x2", "10");
			Validator.Validate("ReadFloat_2", "10");
			Validator.Validate("WriteFloat_2", "99");
			Validator.Validate("NativeStaticFloat ref written", "99");
			Validator.Validate("ReadInt_2", "1114");
			Validator.Validate("Cross Class Static Field", "321");

			Validator.Validate("NativeOutVec3", "(12, 8, 0)");
			Validator.Validate("CilOutVec3", "(1, 2, 3)");
			Validator.Validate("NativeOutInt", "42");
			Validator.Validate("CilOutInt", "22");
			Validator.Validate("NativeOutVec3AlreadyInit", "(12, 8, 0)");
			Validator.Validate("PrivateBoolOutSuccess", "True");
			Validator.Validate("PrivateBoolOutInt", "1111");
			Validator.Validate("PrivateBoolOutAlreadyInitSuccess", "True");
			Validator.Validate("PrivateBoolOutAlreadyInitInt", "1111");
			Validator.Validate("PrivateComplexOutSuccess", "True");
			Validator.Validate("PrivateComplexOutLabel", "private-complex");
			Validator.Validate("PrivateComplexOutPosition", "(9, 4, 2)");
			Validator.Validate("PrivateComplexOutScore", "321");
			Validator.Validate("PrivateComplexOutLives", "7");
			Validator.Validate("PrivateComplexOutPeer", "12345");
			Validator.Validate("PrivateComplexOutAlreadyInitSuccess", "True");
			Validator.Validate("PrivateComplexOutAlreadyInitLabel", "private-complex");
			Validator.Validate("PrivateComplexOutAlreadyInitPosition", "(9, 4, 2)");
			Validator.Validate("PrivateComplexOutAlreadyInitScore", "321");
			Validator.Validate("PrivateComplexOutAlreadyInitLives", "7");
			Validator.Validate("PrivateComplexOutAlreadyInitPeer", "12345");
			Validator.Validate("myBehaviour3Arr Length", "2");
			Validator.Validate("myBehaviour3Arr 0", "123");
			Validator.Validate("myBehaviour3Arr 1", "456");
			Validator.Validate("myBehaviour3Arr 1 changed", "789");

			Validator.Validate("ThrowFromOtherBehaviour1", "caught");
			Validator.Validate("ThrowFromOtherBehaviour2", "caught");
			Validator.Validate("ThrowFromOtherBehaviour2Finally", "finally");
			Validator.Validate("ThrowFromOtherConstructor", "caught");

			Cilbox.CilboxProxy inheritProxy = inheritGo.GetComponents<Cilbox.CilboxProxy>()[0];
			InvokeProxyMethod( inheritProxy, "Start" );
			Validator.Validate( "Inherit Base Field", "555" );
			Validator.Validate( "Inherit Derived Field", "222" );

			// Security (PR #95): an inherited PRIVATE field of a non-whitelisted type is rejected at load (type -> null), while a legal inherited field is kept.
			Cilbox.CilboxClass secFieldCls = cb.GetClass("TestCilbox.SecFieldDerived");
			int secIllegalIdx = secFieldCls != null ? System.Array.IndexOf(secFieldCls.instanceFieldNames, "secretIllegal") : -1;
			int secLegalIdx = secFieldCls != null ? System.Array.IndexOf(secFieldCls.instanceFieldNames, "secretLegal") : -1;
			Validator.Set("Sec Inherited Illegal Field Rejected", (secIllegalIdx >= 0 && secFieldCls.instanceFieldTypes[secIllegalIdx] == null).ToString());
			Validator.Set("Sec Inherited Legal Field Kept", (secLegalIdx >= 0 && secFieldCls.instanceFieldTypes[secLegalIdx] != null).ToString());
			Validator.Validate("Sec Inherited Illegal Field Rejected", "True");
			Validator.Validate("Sec Inherited Legal Field Kept", "True");

			Validator.Validate( "NativeStructCtor Vector2", "<3.5, 4.5>" );
			Validator.Validate( "NativeStructCtor Quaternion x", "0.5" );
			Validator.Validate( "NativeStructCtor Quaternion y", "0.25" );
			Validator.Validate( "NativeStructCtor Quaternion z", "0.75" );
			Validator.Validate( "NativeStructCtor Quaternion w", "1" );

			Cilbox.CilboxProxy virtualProxy = virtualGo.GetComponents<Cilbox.CilboxProxy>()[0];
			InvokeProxyMethod( virtualProxy, "Start" );
			Validator.Validate( "Virtual Dispatch", "derived" );

			Validator.Validate( "Char Trailing Eq", "2" );
			Validator.Validate( "Char Code A", "65" );

			Validator.ValidateCount($"CilboxDisabled_{cb.GetType().FullName}", 0 );

			if( runPerf )
			{
				RunPerfSuite(cb, perfRootProxy, perfPeerProxy);
			}

			Validator.Validate( "Empty String Field Null", "False" );
			Validator.Validate( "Empty String Field Length", "0" );

			Validator.Validate( "StargClamp", "210" );

			Validator.Validate( "Box Bool RoundTrip", "True" );

			Validator.Validate( "isinst BoxedFloat is bool", "False" );
			Validator.Validate( "isinst BoxedFloat is int", "False" );
			Validator.Validate( "isinst BoxedFloat is float", "True" );
			Validator.Validate( "isinst BoxedInt is bool", "False" );
			Validator.Validate( "isinst BoxedInt is int", "True" );

			Validator.Validate("NegInt", "-42");
			Validator.Validate("NegIntMin", "-2147483648");
			Validator.Validate("NegLong", "-100");
			Validator.Validate("NegLongMin", "-9223372036854775808");
			Validator.Validate("NegFloat", "-0.1");
			Validator.Validate("NegFloatNan", "NaN");
			Validator.Validate("NegFloatInfinity", "-Infinity");
			Validator.Validate("NegDouble", "-0.1");
			Validator.Validate("NegDoubleNan", "NaN");
			Validator.Validate("NegDoubleInfinity", "Infinity");

			Validator.Validate("UintShr", "134217728");
			Validator.Validate("UintToUlong", "2147483649");
			Validator.Validate("UintShlShr", "16777206");
			Validator.Validate("UintAsIntToLong", "-10");
			Validator.Validate("UintAsIntDiv", "-3");
			Validator.Validate("UintAsIntRem", "-1");
			Validator.Validate("UintAsIntLess", "True");
			Validator.Validate("UintLess", "False");
			Validator.Validate("UintAsIntToDouble", "-10");
			Validator.Validate("UintToDouble", "4294967286");
			Validator.Validate("UlongShr", "268435455");
			Validator.Validate("UlongAsLongDiv", "-3");
			Validator.Validate("UlongAsLongRem", "-1");
			Validator.Validate("UlongAsLongLess", "True");
			Validator.Validate("UlongAsLongToDouble", "-10");
			Validator.Validate("BoolArrayStore", "True");
			Validator.Validate("SbyteArrayStore", "-5");

			Validator.Validate("DelegateFunc0", "11");
			Validator.Validate("DelegateFunc1", "42");
			Validator.Validate("DelegateFunc2", "1:2");
			Validator.Validate("DelegateFunc3", "3");
			Validator.Validate("DelegateFunc4", "10");
			Validator.Validate("DelegatePredicate", "True");
			Validator.Validate("DelegateComparison", "1");
			Validator.Validate("DelegateFuncEnum", "SecondValue");
			Validator.Validate("DelegateFuncNull", "True");
			Validator.Validate("DelegateAction", "9");

			Cilbox.CilboxProxy getCompDriverProxy = getCompDriverGo.GetComponents<Cilbox.CilboxProxy>()[0];
			InvokeProxyMethod( getCompDriverProxy, "Start" );
			Validator.Validate( "GetComponent Polymorphic Tag", "100" );

			// Security (PR #98): the baked base-class chain records the [Cilboxable] ancestor but NOT the prohibited (non-[Cilboxable]) one.
			Cilbox.CilboxClass secInheritsCls = cb.GetClass("TestCilbox.SecInheritsProhibited");
			Validator.Set("Sec BaseClasses Has Cilboxable Ancestor", (secInheritsCls != null && System.Array.IndexOf(secInheritsCls.baseClassNames, "TestCilbox.SecCilboxableMid") >= 0).ToString());
			Validator.Set("Sec BaseClasses Omits Prohibited Ancestor", (secInheritsCls != null && System.Array.IndexOf(secInheritsCls.baseClassNames, "TestCilbox.SecProhibitedBase") < 0).ToString());
			Validator.Validate("Sec BaseClasses Has Cilboxable Ancestor", "True");
			Validator.Validate("Sec BaseClasses Omits Prohibited Ancestor", "True");

			cb.disabled = false;
			Cilbox.CilboxProxy isoFaultProxy = null;
			Cilbox.CilboxProxy isoSiblingProxy = null;
			foreach( Cilbox.CilboxProxy p in isoFaultGo.GetComponents<Cilbox.CilboxProxy>() )
			{
				if( p.className.Contains( "IsolationFaultBehaviour" ) ) isoFaultProxy = p;
				else if( p.className.Contains( "IsolationSiblingBehaviour" ) ) isoSiblingProxy = p;
			}
			Cilbox.CilboxProxy isoSurvivorProxy = isoSurvivorGo.GetComponents<Cilbox.CilboxProxy>()[0];
			isoFaultProxy.RuntimeProxyLoad();
			isoSiblingProxy.RuntimeProxyLoad();
			isoSurvivorProxy.RuntimeProxyLoad();
			Validator.Set( "Isolation Survivor Target Resolved", (GetProxyFieldObject( isoSurvivorProxy, "target" ) != null).ToString() );
			Validator.Set( "Isolation Fault Post", "skipped" );
			Validator.Set( "Isolation Sibling Post", "skipped" );
			try
			{
				isoFaultProxy.cls.InterpretMethod( isoFaultProxy, "StartTest", Array.Empty<object>() );
				Validator.Set( "Isolation Fault Threw", "no" );
			}
			catch( Exception )
			{
				Validator.Set( "Isolation Fault Threw", "yes" );
			}
			Validator.Set( "Isolation Fault Proxy Disabled", isoFaultProxy.disabled.ToString() );
			Validator.Set( "Isolation Sibling Proxy Disabled", isoSiblingProxy.disabled.ToString() );
			Validator.Set( "Isolation Box Disabled After Fault", cb.disabled.ToString() );
			InvokeProxyMethod( isoSurvivorProxy, "Update" );
			InvokeProxyMethod( isoFaultProxy, "Update" );
			InvokeProxyMethod( isoSiblingProxy, "Update" );
			Validator.Validate( "Isolation Fault Started", "yes" );
			Validator.Validate( "Isolation Fault Threw", "yes" );
			Validator.Validate( "Isolation Fault Proxy Disabled", "True" );
			Validator.Validate( "Isolation Sibling Proxy Disabled", "False" );
			Validator.Validate( "Isolation Box Disabled After Fault", "False" );
			Validator.Validate( "Isolation Survivor Ran", "yes" );
			Validator.Validate( "Isolation Survivor Target Resolved", "True" );
			Validator.Validate( "Isolation Fault Post", "skipped" );
			Validator.Validate( "Isolation Sibling Post", "ran" );
			Validator.Validate( "Isolation Reach Method", "blocked" );
			Validator.Validate( "Isolation Reach Field", "blocked" );

			CilboxClass tcb = cb.GetClass($"{nameof(TestCilbox)}.{nameof(TestCilboxBehaviour)}");
			proxy.disabled = false;
			object res = tcb.InterpretMethod(proxy, "CustomMethodByName", Array.Empty<object>());
			Validator.Validate("CustomMethodByName", "ran");
			Validator.Set("CustomMethodByName Result", $"{(int)res}");
			Validator.Validate("CustomMethodByName Result", "5");

			return -1 * Validator.NumValidationErrors();
		}

		private static void ValidateTimeoutStrikes()
		{
			long second = System.Diagnostics.Stopwatch.Frequency;
			var cases = new[]
			{
				("No repeat strike before deadline", new long[] { 1, 1, 1, 2, 3 }, new[] { false, false, false, false, true }),
				("Rolling timeout window", new long[] { 1, 41, 62, 63 }, new[] { false, false, false, true }),
				("Timeout at 60 second boundary", new long[] { 1, 31, 61, 62 }, new[] { false, false, false, true }),
				("Expired timeout strikes", new long[] { 1, 2, 600, 601, 602 }, new[] { false, false, false, false, true }),
				("Long stall counts once", new long[] { 600, 600, 601, 602 }, new[] { false, false, false, true }),
				("History after third strike", new long[] { 1, 2, 3, 61, 62 }, new[] { false, false, true, true, true }),
			};
			foreach( var (name, times, expected) in cases )
			{
				var box = new CilboxTester { interpreterAccountingCumulitiveTicks = second };
				for( int i = 0; i < times.Length; i++ )
				{
					string key = $"{name} #{i + 1}";
					Validator.Set(key, box.CheckTimeout(times[i] * second).ToString());
					Validator.Validate(key, expected[i].ToString());
				}
				Validator.Set(name + " forgiven accounting", box.interpreterAccountingCumulitiveTicks.ToString());
				Validator.Validate(name + " forgiven accounting", "0");
			}

			// Exercise both real timeout paths with a tiny method: 64 nops, then ret.
			foreach( bool nested in new[] { false, true } )
			{
				var box = new CilboxTester();
				var proxy = new Cilbox.CilboxProxy { box = box };
				byte[] body = new byte[65];
				body[64] = 0x2a;
				var method = new CilboxMethod();
				method.Load(new CilboxClass { box = box, className = "TimeoutTest" }, new SerializedMethod
				{
					methodName = "Run", fullSignature = "Void Run()", isStatic = true, isVoid = true,
					body = body, locals = Array.Empty<SerializedField>(), parameters = Array.Empty<SerializedField>(),
					exceptionHandlers = Array.Empty<SerializedExceptionHandler>()
				});
				for( int strike = 1; strike <= 3; strike++ )
				{
					// Simulate a stall without sleeping or relying on machine speed.
					box.interpreterAccountingCumulitiveTicks = box.timeoutLengthUs * box.interpreterTicksInUs + second;
					bool timedOut = false;
					try
					{
						if( nested ) box.InterpreterEntry(method);
						try { method.Interpret(proxy, Array.Empty<object>()); }
						finally { if( nested ) box.InterpreterExit(); }
					}
					catch( CilboxException ) { timedOut = true; }
					string key = $"{(nested ? "Nested" : "Opcode")} timeout strike {strike}";
					Validator.Set(key, timedOut.ToString());
					Validator.Validate(key, (strike == 3).ToString());
					Validator.Set(key + " depth", box.interpreterAccountingDepth.ToString());
					Validator.Validate(key + " depth", "0");
				}
			}
		}

		private static void ValidateNegativeFieldsObjectIndex()
		{
			Cilbox.CilboxProxy proxy = new Cilbox.CilboxProxy();
			proxy.fieldsObjects = new List<UnityEngine.Object>();

			SerializedProxyField spf  = new SerializedProxyField
			{
				fieldType = (byte)ProxyFieldType.ObjectRef,
				fieldObjectIndex = -1,
			};

			MethodInfo method = typeof(Cilbox.CilboxProxy).GetMethod(
				"LoadProxyFieldStackElement",
				BindingFlags.Instance | BindingFlags.NonPublic);
			if( method == null )
			{
				Validator.Set("Negative fieldsObjects index", "missing method");
				return;
			}

			try
			{
				StackElement refElement = default;
				object[] args = new object[] { spf, refElement, "badField" };
				object result = method.Invoke(proxy, args);
				bool loaded = result is bool b && b;
				Validator.Set("Negative fieldsObjects index", loaded ? "loaded" : "ignored");
			}
			catch (Exception e)
			{
				Validator.Set("Negative fieldsObjects index", e.GetType().Name);
			}
		}
	}
}

