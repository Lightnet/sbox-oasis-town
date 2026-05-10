using Sandbox;
using System;

public sealed class RaycastMarker : Component
{

	[Property] public GameObject Player { get; set; } // player

	[Property] public GameObject Marker { get; set; } // marker

	[Property] public GameObject Prefab { get; set; } // plant

	[Property] public GameObject SelectObject { get; set; } // 

	[Property] public float Distance  { get; set; } = 2000f;
	[Property] public float GridSize  { get; set; } = 32f;

	[Property] public Vector3 OffSet  { get; set; }

	[Property] public bool IsBuild  { get; set; }

	[Property] public bool IsPlace  { get; set; }

	[Property] public bool IsOverLap  { get; set; }

	protected override void OnUpdate()
	{

		if(Player == null ) return;

		// 1. Get the camera from the current scene
		var cam = Scene.Camera;
		if ( cam == null ) return;

		// Log.Info( $"Mouse Position: {Mouse.Position}" );

		// 2. Mouse.Position is normalized (0-1), so use ScreenNormalToRay
		// center screen
		// var ray = cam.ScreenPixelToRay( Mouse.Position ); // mouse position works. screen// note it need mouse to visiable to work
		var ray = cam.ScreenNormalToRay( new Vector2( 0.5f, 0.5f ) );// works 0-1 

		IsOverLap = false;
		var trace_plant = Scene.Trace
				.Ray( ray, Distance )
				.IgnoreGameObject( Marker )
				.IgnoreGameObject( Player )
				.WithTag("plant")
				.Run();
		if ( trace_plant.Hit )
		{
			// Log.Info("hit plant...");
			IsOverLap=true;
			SelectObject = trace_plant.GameObject;
		}

		// 3. Run the trace
		var trace = Scene.Trace
				.Ray( ray, Distance )
				.IgnoreGameObject( Marker )
				.IgnoreGameObject( Player )
				.Run();

		if ( trace.Hit )
		{
			// Log.Info( "hit.." );
			if ( Marker != null ){
				Vector3 pos = trace.EndPosition;
				// Snap to grid
				float grid = GridSize; // 32f by default
				Vector3 snapped = new Vector3(
        	MathF.Round(pos.x / grid) * grid,
        	MathF.Round(pos.y / grid) * grid,
        	MathF.Round(pos.z / grid) * grid
    		);
				// Marker.WorldPosition = trace.EndPosition;
				Marker.WorldPosition = snapped;
				// Optional: visualize the grid size
    		DebugOverlay.Box( snapped + OffSet, new Vector3(GridSize), Color.Yellow, 0.016f );
			}
			IsPlace = true;
		}else{
			IsPlace = false;
		}

		
		if (Input.Pressed("build")){
			if(IsOverLap == true){
				// Log.Info("Over Lap Plant");
				return;
			}
			if(IsPlace == true){
				if(Prefab != null){
					Prefab.Clone(Marker.WorldPosition);
				}
			}
		}

		if(Input.Pressed("Destroy")){
			if(SelectObject != null){
				SelectObject.Root.Destroy();
			}
			
		}

	}
}
