using UnityEngine;
using UnityEngine.UIElements;
using TweenApi = RD.Tween.Tween;

namespace RD.Tween.Examples
{
	/// <summary>
	/// One tab of the showcase. A page builds its UI once, starts its animations on Enter and kills everything it owns on
	/// Exit, so switching tabs never leaves tweens running in the background.
	/// </summary>
	internal abstract class ShowcasePage
	{
		protected ShowcasePage(ShowcaseContext context)
		{
			Context = context;
		}

		public abstract string Title { get; }

		public abstract string Subtitle { get; }

		/// <summary>A short code line shown in the header.</summary>
		public abstract string Snippet { get; }

		/// <summary>True when the page shows 3D objects rendered by the scene camera behind the UI.</summary>
		public virtual bool UsesWorld => false;

		public VisualElement Root { get; private set; }

		protected ShowcaseContext Context { get; }

		public void Build()
		{
			Root = new VisualElement();
			Root.AddToClassList("page");
			Construct(Root);
		}

		public virtual void Enter()
		{
		}

		public virtual void Exit()
		{
			TweenApi.Kill(this);
		}

		public virtual void Tick()
		{
		}

		public virtual void Dispose()
		{
			TweenApi.Kill(this);
		}

		protected abstract void Construct(VisualElement root);

		protected GameObject CreatePrimitive(PrimitiveType type, string name, Vector3 localPosition, Color color, float scale = 1f)
		{
			GameObject go = GameObject.CreatePrimitive(type);
			go.name = name;
			Object.Destroy(go.GetComponent<Collider>());
			go.transform.SetParent(Context.WorldRoot, false);
			go.transform.localPosition = localPosition;
			go.transform.localScale = Vector3.one * scale;

			var renderer = go.GetComponent<Renderer>();
			renderer.material.color = color;
			return go;
		}
	}
}
