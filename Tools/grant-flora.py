import sqlite3
import sys

if len(sys.argv) > 1:
	count = int(sys.argv[1])
else:
	count = 1

if len(sys.argv) > 2:
	grade = int(sys.argv[2])
else:
	grade = 3

if len(sys.argv) > 3:
	if sys.argv[3] == "flora":
		flora_type = "00"
	elif sys.argv[3] == "awk":
		flora_type = "01"
	elif sys.argv[3] == "moria":
		flora_type = "10"
		if grade < 5: grade = 5
	elif sys.argv[3] == "kirke":
		flora_type = "61"
		grade = 6
	elif sys.argv[3] == "legend":
		flora_type = "41"
		grade = 6

connection = sqlite3.connect("../chainstrike.db")
flora_id = f"93{flora_type}{grade}0"

cursor = connection.cursor()
while count > 0:
	cursor.execute(f"""
	INSERT INTO characters
	(owner_id, id, level, type, experience, upgrade_state, battle_deck, guild_battle_deck,
	skill_1_level, skill_2_level, skill_3_level, skill_4_level, skill_5_level, skill_6_level, skill_7_level, 
	leader_skill_level, locked, enchant_experience, enchant_level, died_in_cronus, died_in_cronus_hard, died_in_guild,
	last_dungeon_use, lobby_assignment, stat_type, expedition_state, transcendence_level, get_api_code, insert_time)
	VALUES
	(1, {flora_id}, 1, 0, 0, 0, 0, 0,
	1, 1, 1, 1, 1, 1, 1,
	1, 0, 0, 0, 0, 0, 0,
	0, 0, 0, 0, 0, 1, 0)
	""")
	count -= 1

connection.commit()
connection.close()