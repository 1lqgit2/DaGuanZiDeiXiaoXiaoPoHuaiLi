using TMPro;
using UnityEngine;

namespace Util
{
	[ExecuteAlways]
	[RequireComponent(typeof(TMP_Text))]
	public class TMPEffects : MonoBehaviour
	{
		public enum PivotMode
		{
			Center = 0,
			BottomLeft = 1,
			BaselineCenter = 2
		}

		[SerializeField]
		[Header("Curvature (Optional)")]
		private bool enableCurvature;

		[SerializeField]
		private AnimationCurve curve;

		[SerializeField]
		private float curveStrength;

		[SerializeField]
		private float slopeSample;

		[Header("Type Scale Reveal (Optional)")]
		[SerializeField]
		private bool enableTypeScale;

		[SerializeField]
		private float charDelay;

		[SerializeField]
		private float animDuration;

		[SerializeField]
		private AnimationCurve scaleCurve;

		[SerializeField]
		private PivotMode pivotMode;

		private TMP_Text _text;

		private TMP_MeshInfo[] _baselineMeshInfo;

		private bool _isPlaying;

		private bool _isHidden;

		private float _startTime;

		private bool HasAnyEffect => false;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void LateUpdate()
		{
		}

		public void RefreshMeshes()
		{
		}

		public void PlayTypeScale()
		{
		}

		public void HideInstant()
		{
		}

		public void ShowInstant()
		{
		}

		public void SetText(string value)
		{
		}

		public void SetTextAndHide(string value)
		{
		}

		public float GetTypeScaleDuration()
		{
			return 0f;
		}

		private void ApplyImmediateState()
		{
		}

		private void CopyBaselineToOutput()
		{
		}

		private void ApplyCurvatureToCache(TMP_MeshInfo[] targetMeshInfo, TMP_TextInfo textInfo)
		{
		}

		private void ApplyTypeScale(float elapsed, bool forceAllZero = false)
		{
		}

		private Vector3 GetPivot(TMP_CharacterInfo c, Vector3[] srcVerts, int vertIndex)
		{
			return default(Vector3);
		}

		private void PushToGeometry()
		{
		}
	}
}
