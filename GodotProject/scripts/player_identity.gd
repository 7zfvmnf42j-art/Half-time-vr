extends CanvasLayer
## Local player identity and creator application screen.
## Server approval, email delivery and credit transactions require the
## authenticated backend; this screen never grants CC locally.

signal close_requested

const PROFILE_PATH := "user://one_touch_profile.cfg"
var player_id := ""
var display_name := "Player"
var credits := 0
var panel: PanelContainer
var name_edit: LineEdit
var email_edit: LineEdit
var creator_edit: LineEdit
var status_label: Label

func _ready() -> void:
	layer = 8
	_load_profile()
	_build_ui()
	visible = false

func _load_profile() -> void:
	var cfg := ConfigFile.new()
	if cfg.load(PROFILE_PATH) == OK:
		player_id = str(cfg.get_value("player", "id", ""))
		display_name = str(cfg.get_value("player", "display_name", "Player"))
		credits = int(cfg.get_value("player", "credits", 0))
	if player_id.is_empty():
		player_id = _new_player_id()
		_save_profile()

func _new_player_id() -> String:
	var bytes := Crypto.new().generate_random_bytes(8)
	return "OT-" + bytes.hex_encode().to_upper()

func _save_profile() -> void:
	var cfg := ConfigFile.new()
	cfg.set_value("player", "id", player_id)
	cfg.set_value("player", "display_name", display_name)
	cfg.set_value("player", "credits", credits)
	cfg.save(PROFILE_PATH)

func _build_ui() -> void:
	var backdrop := ColorRect.new()
	backdrop.color = Color(0.005, 0.018, 0.028, 0.94)
	backdrop.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(backdrop)

	var centre := CenterContainer.new()
	centre.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
	add_child(centre)

	panel = PanelContainer.new()
	panel.custom_minimum_size = Vector2(620, 0)
	centre.add_child(panel)
	var style := StyleBoxFlat.new()
	style.bg_color = Color(0.025, 0.075, 0.095, 1.0)
	style.border_color = Color(0.18, 0.82, 0.48)
	style.set_border_width_all(2)
	style.set_corner_radius_all(16)
	style.content_margin_left = 28
	style.content_margin_right = 28
	style.content_margin_top = 24
	style.content_margin_bottom = 24
	panel.add_theme_stylebox_override("panel", style)

	var layout := VBoxContainer.new()
	layout.add_theme_constant_override("separation", 12)
	panel.add_child(layout)

	var title := Label.new()
	title.text = "ONE TOUCH  /  PLAYER PROFILE"
	title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	title.add_theme_font_size_override("font_size", 28)
	title.add_theme_color_override("font_color", Color(0.3, 1.0, 0.62))
	layout.add_child(title)

	var id_label := Label.new()
	id_label.name = "PlayerId"
	id_label.text = "PLAYER ID   " + player_id
	id_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	id_label.add_theme_font_size_override("font_size", 19)
	layout.add_child(id_label)

	var credits_label := Label.new()
	credits_label.text = "CREDITS   " + str(credits)
	credits_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	layout.add_child(credits_label)

	layout.add_child(_section_label("DISPLAY NAME"))
	name_edit = LineEdit.new()
	name_edit.text = display_name
	name_edit.placeholder_text = "Choose your player name"
	layout.add_child(name_edit)

	var save_button := Button.new()
	save_button.text = "SAVE PLAYER NAME"
	save_button.custom_minimum_size.y = 48
	save_button.pressed.connect(_save_name)
	layout.add_child(save_button)

	layout.add_child(_section_label("CREATOR CODE APPLICATION"))
	var explainer := Label.new()
	explainer.text = "Apply with the email linked to your account. Applications must be reviewed before CC is awarded."
	explainer.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	layout.add_child(explainer)

	email_edit = LineEdit.new()
	email_edit.placeholder_text = "Account email"
	email_edit.virtual_keyboard_type = LineEdit.KEYBOARD_EMAIL
	layout.add_child(email_edit)

	creator_edit = LineEdit.new()
	creator_edit.placeholder_text = "Creator name"
	layout.add_child(creator_edit)

	var apply_button := Button.new()
	apply_button.text = "SUBMIT CC APPLICATION"
	apply_button.custom_minimum_size.y = 48
	apply_button.pressed.connect(_submit_application)
	layout.add_child(apply_button)

	status_label = Label.new()
	status_label.text = "CC status: Not applied"
	status_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	status_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	layout.add_child(status_label)

	var close_button := Button.new()
	close_button.text = "BACK TO MAIN MENU"
	close_button.custom_minimum_size.y = 44
	close_button.pressed.connect(func(): close_requested.emit())
	layout.add_child(close_button)

func _section_label(value: String) -> Label:
	var label := Label.new()
	label.text = value
	label.add_theme_color_override("font_color", Color(0.3, 1.0, 0.62))
	label.add_theme_font_size_override("font_size", 17)
	return label

func _save_name() -> void:
	var chosen := name_edit.text.strip_edges()
	if chosen.length() < 3 or chosen.length() > 18:
		status_label.text = "Choose a name between 3 and 18 characters."
		return
	display_name = chosen
	_save_profile()
	status_label.text = "Player name saved."

func _submit_application() -> void:
	var email := email_edit.text.strip_edges()
	var creator := creator_edit.text.strip_edges()
	if not email.contains("@") or not email.contains("."):
		status_label.text = "Enter a valid account email."
		return
	if creator.length() < 3 or creator.length() > 24:
		status_label.text = "Creator name must be 3–24 characters."
		return
	# Do not claim submission or approval: the authenticated CC API and
	# email provider are not configured in this repository yet.
	status_label.text = "Application form complete. Online submission and approval email will activate when the One Touch account server is connected."

func open_profile() -> void:
	visible = true

func close_profile() -> void:
	visible = false
