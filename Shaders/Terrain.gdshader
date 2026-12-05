shader_type spatial;

uniform vec3 grassColor: source_color;
uniform vec3 dirtColor: source_color;
uniform vec3 crustColor: source_color;
uniform vec3 mantleColor: source_color;
uniform vec3 coreColor: source_color;

void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment() {
	int id = int(round(COLOR.r * 255.0));

	vec3 c = vec3(0.0, 0.0, 0.0);
	if (id == 1) c = grassColor;
	else if (id == 2) c = dirtColor;
	else if (id == 3) c = crustColor;
	else if (id == 4) c = mantleColor;
	else if (id == 5) c = coreColor;

	ALBEDO = c;
}

//void light() {
//	// Called for every pixel for every light affecting the material.
//	// Uncomment to replace the default light processing function with this one.
//}
