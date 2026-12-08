shader_type canvas_item;

uniform vec4 tint : source_color = vec4(0.35, 0.7, 1.0, 1.0);
uniform float alpha = 0.6;
uniform float line_every = 3.0;       // una línea cada N píxeles del sprite
uniform float line_strength = 0.35;
uniform float scroll_speed = 6.0;     // píxeles por segundo
uniform float pulse_speed = 3.0;

void fragment() {
    vec4 tex = texture(TEXTURE, UV);

    // Monocromo: conserva el volumen del dibujo, pero todo en el color del plano
    float lum = dot(tex.rgb, vec3(0.299, 0.587, 0.114));
    vec3 col = tint.rgb * (0.55 + 0.6 * lum);

    // Líneas horizontales alineadas a los píxeles del sprite, desplazándose
    float row = floor(UV.y / TEXTURE_PIXEL_SIZE.y + TIME * scroll_speed);
    float line = mod(row, line_every) < 1.0 ? 1.0 : 0.0;
    col += line * line_strength;

    // Pulso suave
    float pulse = 0.85 + 0.15 * sin(TIME * pulse_speed);

    COLOR = vec4(col, tex.a * alpha * pulse);
}