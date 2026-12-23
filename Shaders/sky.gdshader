shader_type sky;

//world space
uniform vec3 cameraPosition = vec3(0.0, 64.0, 0.0);
uniform vec3 planetCenter = vec3(0.0, 0.0, 0.0);
uniform vec3 sunDirection = vec3(1.0,1.0,0.0);
uniform float sunIntensity = 1.0;
uniform sampler2D sunLUT : filter_linear, repeat_disable;

uniform float atmosphereHeight = 300.0f; //height of atmosphere
uniform float scaleHeight = 3.0f;      //how fast atmosphere gets thinner
uniform float planetRadius = 64.0f;

const int steps = 32; //how many points sampled per ray
const int inSteps = 16; //how many points sampled per single scatter ray

const vec3 lamda = vec3(0.700f, 0.540f, 0.49f); //colors in micrometers
const float kr = 0.0025f; //scattering constant
const vec3 scatteringCoefficient = kr / pow(lamda, vec3(4.0f)); //K(lamda)

vec3 sunOpticalDepth(vec3 pos, vec3 sunDir){
	vec3 rayleighCoefficient = ((4.0f*PI) * scatteringCoefficient) / scaleHeight;
	vec3 o = pos - planetCenter;
	float r = length(o);
	float h = clamp((r - planetRadius) / atmosphereHeight, 0.0f, 1.0f);
	float mu = dot(o / r, sunDir);
	float density = texture(sunLUT, vec2(mu * 0.5f + 0.5f, h)).r; //no exp, no -1
	return density * rayleighCoefficient;
}

float getHeight(vec3 p){
	return length(p - planetCenter) - planetRadius;
}

//distance along ray to exit the atmosphere sphere
float distanceToAtmosphere(vec3 start, vec3 direction){
	vec3 o = start - planetCenter;
	float outer = planetRadius + atmosphereHeight;
	float b = dot(o, direction);
	vec3 perp = o - direction * b; 
	float disc = outer * outer - dot(perp, perp);
	return -b + sqrt(max(disc, 0.0f));
}

//distance along ray to hit the planet surface, or -1.0 if it doesn't
float distanceToPlanet(vec3 start, vec3 direction){
	vec3 o = start - planetCenter;
	float b = dot(o, direction);
	vec3 perp = o - direction * b;
	float disc = planetRadius * planetRadius - dot(perp, perp);
	if (disc < 0.0f) return -1.0f;
	float t = -b - sqrt(disc);
	return t > 0.0f ? t : -1.0f;
}

vec3 getInScatter(vec3 start, vec3 direction, float phase){
	vec3 rayleighCoefficient = ((4.0f*PI) * scatteringCoefficient) / scaleHeight;
	vec3 inScatterAcc = vec3(0.0f);
	vec3 viewDepth = vec3(0.0f); //optical depth camera -> current sample

	float maxDist = distanceToAtmosphere(start, direction);
	float planetHit = distanceToPlanet(start, direction);

	float stepSize = maxDist / float(inSteps);
	vec3 sunDir = normalize(sunDirection);

	for(int i = 0; i < inSteps; i++){
		vec3 pos = start + direction * (stepSize * (float(i) + 0.5f));
		float height = max(getHeight(pos), 0.0f);

		float localDensity = exp(-height / scaleHeight);
		viewDepth += localDensity * stepSize * rayleighCoefficient;

		vec3 attenuation = exp(-(sunOpticalDepth(pos, sunDir) + viewDepth));
		inScatterAcc += localDensity * attenuation * stepSize;
	}

	return inScatterAcc * rayleighCoefficient * phase;
}


void sky() {

	vec3 rayDirection = EYEDIR;
	vec3 sunDir = normalize(sunDirection);
	vec3 up = normalize(cameraPosition - planetCenter);

	float cosTheta = dot(rayDirection, sunDir);
	float phase = 0.7f * (1.0f + (cosTheta * cosTheta));

	vec3 inScatter = getInScatter(cameraPosition, rayDirection, phase);

	bool hitsPlanet = distanceToPlanet(cameraPosition, rayDirection) > 0.0f;

	//sun circle (hidden if the planet is in front of it)
	if (cosTheta > 0.999f && !hitsPlanet) {
		COLOR = vec3(1.0);
	}

	//sky
	else {
		//glow around sun
		float glow = smoothstep(0.996f, 0.9999f, cosTheta) * 0.30f;
		COLOR = (inScatter + vec3(1.0) * inScatter * glow) * sunIntensity;
	}
}
