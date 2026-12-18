shader_type spatial;

uniform vec3 grassColor: source_color;
uniform vec3 dirtColor: source_color;
uniform vec3 crustColor: source_color;
uniform vec3 mantleColor: source_color;
uniform vec3 coreColor: source_color;
uniform float jitterAmount = 0.2;

// Hash a vec3 into a vec3 with components in the range [0, 1)
vec3 hash33(vec3 p) {
	p = fract(p * vec3(0.1031, 0.1030, 0.0973));
	p += dot(p, p.yxz + 33.33);
	return fract((p.xxy + p.yxx) * p.zyx);
}


void vertex() {
		vec3 offset = (hash33(VERTEX) * 2.0 - 1.0) * jitterAmount;
	VERTEX += offset;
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
