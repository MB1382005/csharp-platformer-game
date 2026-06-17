using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Windows.Forms;
using static project.Form1;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

namespace project
{
         // error ==> bullet  change all 
    public partial class Form1 : Form
    {

        bool end_game = false;
        bool GoToFinal = false;
        bool theend = false;
        bool GoToFinalBoss = false;
        int lockedtimer = 0;
        bool locked = false;
        OVER gameover = new OVER();
        OVER youwin = new OVER();
        OVER Intro = new OVER();
        bool go_fire = false;
        bool hellcold = false;
        bool loadprocess = false;
        bool go_dragon = false;
        bool FinalSetup = false;

        // intro  
        bool introo = true;
        bool tooncaled = false;
        //bool start = false;
        bool last = false;
        bool calledelevetor = false;
        bool check1 = false;
        Bitmap off_image;
        int heroSpeed = 5;
        int heroSpeedrun = 20;
        actorimg hero = new actorimg();
        actorimg engu = new actorimg();
        actorimg lizard = new actorimg();
        actorimg medusa = new actorimg();
        actorimg dragon = new actorimg();
        actorimg Wolf = new actorimg();
        actorimg Hell = new actorimg();
        actorimg toon = new actorimg();

        int ct_n_life = 2;
        List<OneLadder> ladders = new List<OneLadder>();
        List<Missile> Rockets = new List<Missile>();
        normal_img ScoreBoard = new normal_img();
        normal_img titleScore = new normal_img();
        //normal_img trap = new normal_img();
        normal_img createdLaser = new normal_img();
        List<normal_img> Heart = new List<normal_img>();
        List<normal_img> traps = new List<normal_img>();

        AdvImg back_ground = new AdvImg();
        Timer t = new Timer();
        Timer t2 = new Timer();
        int counterjump = 0;
        int screenMiddle = 0;
        int counter = 0;
        int lastStep = 999;

        int wolfMoveCount = 0;
        int number_enemys = 0;
        bool End_Level_Two = false;
        bool RocketSetuped = false;
        int targetX = 0;
        int hellfinalattck = 0;
        List<actorimg> Enemys = new List<actorimg>();
        int score = 0;
        int enemiesKilled = 0;
        int level = 1;
        int bk_x = 0;
        int bk_y = 550;
        int Ground;
        int startX;
        int spacefonter = 40;
        bool Calledlizard = false;
        bool attacking = false;
        bool scrollhalfone = false;
        bool scrollhalftwo =false;
        bool CalledWolf = false;
        bool finalBart = false;
        bool padssetuped = false;
        bool Calleddragon = false;
        bool Calledmedusa = false;
        bool heroToElvetor = false;
        bool stepChanged = true;
        bool INLA = false;

        bool show_half_level1 = false;
        int scroll_h = 0;
        bool freearea = true;
        int _3_scroll_h = 0;
        int num_enemy_part_1_l1 = 2;
        int old_wolf_x = 600;
        int old_wolf_y;
        int selam = 850;
        int jumpCount = 0;
        int maxJump = 2;
        int scoreBoardX;
        int scoreBoardY;
        int boardWidth = 200;
        int boardHeight = 170;
        bool isJumping = false;
        bool gotonextlevel = false;
        bool firstone = false;
        bool ON_level_3 = false;
        List<pads> steps = new List<pads>();
        bool Laddersetuped = false;
        int dx = 0;
        int ct = 0;
        int hurt_distnce = 0;
        elvetor Elvetor = new elvetor();
        Random ran = new Random();

        normal_img HP_Bonus = new normal_img();
        normal_img HeartBouns = new normal_img();
        normal_img Damage_Bonus = new normal_img();
        normal_img FinalKey = new normal_img();
        normal_img finalGate = new normal_img();

        /*----------x_laser-----------------*/
        int x_laser = 200;
        normal_img Bossimg = new normal_img() ;
        normal_img Spaceship = new normal_img() ;

        int y_laser = 200;
        Laser dLaser = new Laser();
        bool calledlaser = false;
        bool from_f = false;

        int speed_walk = 15;
        int speed_retreat = 9;

        int attackTimer = 0;
        int teleportTimer = 0;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            this.Paint += Form1_Paint;
            this.WindowState = FormWindowState.Maximized;
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
            this.MouseDown += Form1_MouseDown;
            this.MouseUp += Form1_MouseUp;
            t.Start();
            t.Tick += T_Tick;
            t2.Tick += T2_Tick;
        }

        private void T2_Tick(object sender, EventArgs e)
        {
            GameOverframe();
            DrawDBuffer(this.CreateGraphics());
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
            }
        }
        void move_roc()
        {
            for(int i =0; i<Rockets.Count; i++)
            {
                if (Rockets[i].y < Ground - 200)
                {
                    Rockets[i].y += 20;
                    Rockets[i].fly_num++;
                    if (Rockets[i].fly_num >= 3)
                    {
                        Rockets[i].fly_num = 0;
                    }
                }
                else
                {
                    ct++;
                    Rockets[i].state = "e";
                    Rockets[i].w = 200;
                    Rockets[i].h = 200;
                    if (ct == 1)
                    { 
                        Rockets[i].x -= 80;
                    }
                    Rockets[i].Explosion_num++;
                    if (Rockets[i].Explosion_num >= 9)
                    {
                        Rockets[0].timer++;
                        if (Rockets[0].timer > 50)
                        {
                            Rockets[0].timer = 0;
                            for (int k = 0; k < Rockets.Count; k++)
                            {
                                Rockets[k].remove = false;
                                if (k == 0)
                                {
                                    Rockets[k].x = ran.Next(10, 100);
                                }
                                else
                                {
                                    Rockets[k].x = Rockets[k - 1].x + 400;
                                }
                                Rockets[k].y = 50;
                                Rockets[k].state = "f";
                                Rockets[k].fly_num = 0;
                                Rockets[k].Explosion_num = 0;
                                Rockets[k].w = 50;
                                Rockets[k].h = 100;
                            }
                        }
                        else
                        {
                            Rockets[i].Explosion_num--;
                            Rockets[i].remove = true;
                        }

                    }
                    if (HeroTouchedRocketExplosion(i))
                    {
                        hero.state = "Dead";
                    }
                    
                }
            }
        }
        
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (hero.state == "run")
            {
                hero.state = "idle";
            }
            if (hero.state == "Dead")
            {
                change_hero_frame_Dead(hero);
            }
        }

        void Call()
        {
            if (RocketSetuped && medusa.state != "Dead")
            {
                move_roc();
            }
            if (engu.state == "Dead" && scrollhalfone)
            {
                if (!CalledWolf)
                {
                    call_wolf();
                }
                if (!Wolf.remove)
                {
                    move_wolf();
                }
            }
            if (Wolf.state == "Dead" && medusa.Called)
            {
                if (!Calledmedusa)
                {
                    call_medusa();
                    setuproc();
                }
                if (medusa.state !="Dead")
                {
                    move_medusa();
                }
            }
            if (medusa.state == "Dead" && lizard.Called && scrollhalftwo)
            {
                if (!Calledlizard)
                {
                    calllizard();

                }
                if (!lizard.remove && lizard.state != "Dead")
                {
                    move_lizard();
                }
            }
            if (GoToFinal)
            {
                if (!calledlaser)
                {
                    setupdLaser();
                }
            }
            if (lizard.state == "Dead")
            {
                if (!Laddersetuped && End_Level_Two == true)
                {
                    setup_Ladder();
                }
            }
            if (calledelevetor)
            {
                Move_Elvetor();
            }
            if (Wolf.remove == true)
            {
                Wolf.state = "Dead";
            }
        }
        void move_hell()
        {
            if (Hell.state == "Dead") return;
            if (!hellcold) return;

            int dist =  Hell.x  -  hero.x ;

            Hell.direction = "R";

            if (attackTimer > 0) attackTimer--;
            if (teleportTimer > 0) teleportTimer--;

            if (dist > 300)
            {
                Hell.state = "walk";
                change_hero_frame(Hell);
                Hell.x -= speed_walk;
            }
            else if (dist > 200)
            {
                Hell.state = "idle";
                change_hero_frame_idel(Hell);
            }
            else if (dist < 200)
            {

                Hell.state = "Shot2";
                if (Hell.timer % 5 == 0)
                {
                    Hell.timer = 0;
                    hero.state = "damage";
                    phframe(hero);
                }
                Hell.timer++;

                change_hero_frame_Shot2(Hell);
            }
            if (Hell.actor_hp.hpnum > 4)
            {
                if (hellfinalattck == 0)
                {
                    Hell.state = "teleport";
                    hellfinalattck++;
                    Hell.x += 200;
                }
                else if (hellfinalattck == 1)
                {
                    Hell.state = "Shot1";
                }
            }

            Hell.actor_hp.x = Hell.x;
        }

        private void T_Tick(object sender, EventArgs e)
        {
            if (introo)
            {
                introdutionframe();
                DrawDBuffer(this.CreateGraphics());
                return;

            }
            if (GoToFinalBoss)
            {
                GameYOUWIN();
                DrawDBuffer(this.CreateGraphics());
                return;
            }
            if (hero.state == "Dead")
            {
                change_hero_frame_Dead(hero);
            }
            if (ON_level_3)
            {
                if (finalBart)
                {
                    if (!GoToFinal)
                    {
                        if (!padssetuped)
                        {
                            padssetup();
                        }
                        else
                        {
                            MovePads();
                        }
                    }
                }
                if (!finalBart)
                {
                    move_hell();
                    move_skill();
                    if (Spaceship.create)
                    {
                        updateSpaceship();
                    }
                }
            }

            if (hero.singleBullet.state == 0)
            {
                if (hero.singleBullet.dir == 1)
                {
                    hero.singleBullet.x += 40;
                }
                else if (hero.singleBullet.dir == -1)
                {
                    hero.singleBullet.x -= 40;
                }
                hero.singleBullet.valid += 40;
                for (int j = 0; j < Enemys.Count; j++)
                {
                    if (Enemys[j].state != "Dead" && !Enemys[j].remove)
                    {
                        direcsingletHit( j);
                    }
                }

                if (hero.singleBullet.valid >= 500)
                {
                    hero.singleBullet.state = -1;
                    from_f = false;
                }
                int framesCount = hero.fire_Bullet;
                int step = 500 / framesCount;

                hero.singleBullet.Bullet_num = hero.singleBullet.valid / step;
            }
            move_engu();

            if (engu.state == "Dead"  && !HP_Bonus.taket)
            {
                HP_Bonus.x = engu.x;
                HP_Bonus.y = engu.y;
                HP_Bonus.create = true;
            }
            if (lizard.state == "Dead"  && !HeartBouns.taket)
            {
                HeartBouns.x = engu.x;
                HeartBouns.y = engu.y;
                HeartBouns.create = true;
            }

            //engu.state = "Dead";
            //medusa.state = "Dead";
            //lizard.state = "Dead";
            /*-------------------------------------------*/
            if (GoToFinal)
            {
                int dx = finalGate.x - hero.x;
                if ((dx <= 500))
                {
                    int step = dx / 100;
                    if (step != lastStep)
                    {
                        finalGate.frame_gate++;
                        if (finalGate.frame_gate >= 5)
                        {
                            finalGate.frame_gate = 0;
                            GoToFinalBoss = true;
                        }
                        lastStep = step;
                    }
                }
            }
            /*-------------------------------------------*/

            if (finalBart  && !FinalKey.taket)
            {
                FinalKey.x = steps[4].x;
                FinalKey.y = steps[4].y - 100;
                FinalKey.w = 130;
                FinalKey.h = 100;
                FinalKey.create = true;
            }
            if (finalBart && !FinalKey.taket)
            {
                FinalKey.create = true;
            }
            /*------------------------------------------------------*/
            laser_();
            Call();
            enemyeffect();
            move_hero();
            if (iftouch(HP_Bonus) && !HP_Bonus.taket)
            {
                HP_Bonus.create = false;
                HP_Bonus.taket = true;
                if (hero.actor_hp.hpnum  > 0)
                {
                    hero.actor_hp.hpnum--;
                }
            }
            if (!GoToFinal)
            {

                for (int i = 0; i < traps.Count; i++)
                {
                    if (iftouch(traps[i]))
                    {
                        GameOver();
                    }
                }
            }
            if (iftouch(HeartBouns) && !HeartBouns.taket)
            {
                HeartBouns.create = false;
                HeartBouns.taket = true;
                if (ct_n_life < 2)
                {
                    ct_n_life++;
                    Heart[ct_n_life].frame_heart = 0;
                }
            }
            if (iftouch(FinalKey) && !FinalKey.taket)
            {
                FinalKey.create = false;
                FinalKey.taket = true;
                GoToFinal = true;
                Final_Gate();
                hero.x = 10;
                hero.y = Ground - hero.h;
            }
           
            if (Laddersetuped)
            {
                if (ladders[0].ishere)
                {
                    freearea = false;
                }
            }
            if (calledelevetor)
            {      
                    freearea = false;
            }
            DrawDBuffer(this.CreateGraphics());
        }
        void enemyeffect()
        {
            for (int i = 0; i < Enemys.Count; i++)
            {
                actorimg enemy_ptr = Enemys[i];
                if (enemy_ptr.state == "Shot1")
                {
                    change_hero_frame_Shot1(enemy_ptr);
                }
                if (enemy_ptr.state == "damage")
                {
                   change_damage(enemy_ptr);
                }
                if (enemy_ptr.state == "Dead"  && !enemy_ptr.remove)
                {
                    change_e_frame_Dead(enemy_ptr);
                }
                if (enemy_ptr.state != "Dead")
                {
                    freearea = false;
                }
                else
                {
                    if (enemy_ptr == engu || enemy_ptr == medusa)
                    {
                        for (int g = 0; g < enemy_ptr.Bullets.Count; g++)
                        {
                            enemy_ptr.Bullets[g].state = -1;
                        }
                    }
                    freearea = true;
                }
            }
        }
        void GameOver()
        {
            hero.Dead_num = hero.actor_frame_Dead - 1;
            end_game = true;
            t.Stop();
            SetupGameOver();
            t2.Start();
        }
        void move_lizard()
        {
            int speed = 10;
            int distance = hero.x - lizard.x;

            lizard.timer++;
            if (distance < 0)
                lizard.direction = "L";
            else
                lizard.direction = "R";

            if (distance > 100)
            {
                lizard.x += speed;
                lizard.actor_hp.x += speed;   
                lizard.state = "walk";
                change_hero_frame(lizard);
                lizard.timer = 0;
            }
            else if (distance < -100)
            {
                lizard.x -= speed;
                lizard.actor_hp.x -= speed;
                lizard.state = "walk";
                change_hero_frame(lizard);
                lizard.timer = 0;
            }
            else
            {
                lizard.state = "idle";

                if (lizard.timer >= 5)
                {
                    lizard.state = "Shot1";
                    change_damage(hero);
                    phframe(hero);
                    lizard.timer = 0;
                    change_hero_frame_Shot1(lizard);
                }              
            }
        }

        void call_medusa()
        {
            Calledmedusa = true; 
            int[] medusa = { 0, 1, 2, 4, 5, 6, 7, 8 , 9 , 10 , 11 };
            medusa_setup();
            emeny_setup("level_1_Enemy/medusa/", medusa, number_enemys);
        }
        void move_medusa()
        {
            int speed = 10;

            if (hero.x < medusa.x - 200)
            {
                medusa.x -= speed;
                medusa.actor_hp.x -= speed;
                medusa.direction = "L";
                medusa.state = "walk";
            }
            else if (hero.x > medusa.x + 200)
            {
                medusa.x += speed;
                medusa.actor_hp.x += speed;
                medusa.direction = "R";
                medusa.state = "walk";
            }
            if  (!locked)
            {
                medusa.timer++;
                if (medusa.timer >= 20)
                {
                    medusa.state = "Shot1";         
                    change_hero_frame_Shot1(medusa);
                    medusa.timer = 0;
                }
            }
            for (int i = 0; i < medusa.Bullets.Count;i++)
            {
                cimage ptr = medusa.Bullets[i];
                if (istouch(i, medusa) && ptr.state != -1)
                {
                    ptr.state = 2;
                    ptr.w = 200;
                    ptr.h = 200;
                    ptr.x = hero.x;
                    ptr.y = hero.y;
                    locked = true;
                    lockedtimer++;
                    if (locked)
                    {
                        lockedtimer++;
                        if (lockedtimer % 10 == 0)
                        {
                            changefireFrame(i, medusa);
                        }
                    }
                }
                else
                {  
                    if (ptr.y < Ground && ptr.state != -1 && ptr.state != 2)
                    {
                        if (medusa.direction == "L" )
                        {
                            ptr.x -= 5;
                        }
                        else
                        {
                            ptr.x += 5;
                        }
                            ptr.y += 5;
                    }
                    else
                    {
                        ptr.state = -1;
                    }
                }
            }
        }
        void ShootSnake()
        {
            medusa.Bullets[medusa.num_bullets].x =  medusa.x;
            medusa.Bullets[medusa.num_bullets].y =  medusa.y;

            medusa.Bullets[medusa.num_bullets].w =  100;
            medusa.Bullets[medusa.num_bullets].h =  100;

            medusa.Bullets[medusa.num_bullets].state = 0;
            medusa.num_bullets++;
            
            if ( medusa.num_bullets >= 9)
            {
                medusa.num_bullets = 0;
            }
        }
        void laser_()
        {
            dLaser.timer++;
            if (dLaser.timer < 30)
            {
                dLaser.x += 2;
                createdLaser.x += 2;
            }
            else if (dLaser.timer < 60)
            {
                dLaser.x -= 2;
                createdLaser.x -= 2;
            }
            else if (dLaser.timer < 80)
            {
                dLaser.h -= 15;
            }
            else if (dLaser.timer < 100)
            {
                dLaser.h += 15;
            }
            else
            {
                dLaser.timer = 0;
            }
            change_dircet_Laser();
            if (HeroTouchedLaserEnd())
            {
                hero.state = "damage";
                phframe(hero);
            }
        }
        bool HeroTouchedLaserEnd( )
        {
            int padTop = 20;
            int padBottom = 25;
            int padLeft = 20;
            int padRight = 35;

            int hitX = hero.x + padLeft;
            int hitY = hero.y + padTop;

            int hitW = hero.w - (padLeft + padRight);
            int hitH = hero.h - (padTop + padBottom);

            if (
                hitX < dLaser.x + dLaser.w &&
                hitX + hitW > dLaser.x &&
                hitY < dLaser.y + dLaser.h &&
                hitY + hitH > dLaser.y
            )
            {
                return true;
            }

            return false;
        }

        bool HeroTouchedRocketExplosion(int i)
        {
            int padTop = 30;
            int padBottom = 30;
            int padLeft = 30;
            int padRight = 30;

            int hitX = hero.x + padLeft;
            int hitY = hero.y + padTop;
            int hitW = hero.w - (padLeft + padRight);
            int hitH = hero.h - (padTop + padBottom);

            if (
                hitX < Rockets[i].x + Rockets[i].w &&
                hitX + hitW > Rockets[i].x &&
                hitY < Rockets[i].y + Rockets[i].h &&
                hitY + hitH > Rockets[i].y
            )
            {
                return true;
            }

            return false;
        }


        void move_wolf()
        {
            Wolf.timer++;
            if (Wolf.state == "idle" && Wolf.timer > 20)
            {
                Wolf.timer = 0;
                if (wolfMoveCount >= 2)
                {
                    wolfMoveCount = 0;
                    startX = Wolf.x;
                    Wolf.state = "Shot1";
                }
                else
                {
                    if (wolfMoveCount % 2 == 0)
                    {
                        Wolf.direction = "L";
                        Wolf.x = ran.Next(hero.x - 500, hero.x);
                    }
                    else
                    {
                        Wolf.direction = "R";
                        Wolf.x = ran.Next(hero.x + 300, hero.x + 800);
                    }
                    Wolf.actor_hp.x = Wolf.x;
                    wolfMoveCount++;
                }
            }
            if (Wolf.state == "Shot1")
            {
                Wolf.x = hero.x + 100;
                Wolf.actor_hp.x = Wolf.x;
                change_hero_frame_Shot1(Wolf);
            }
            if (Wolf.state == "return")
            {
                Wolf.x = startX;
                Wolf.actor_hp.x = Wolf.x;
                Wolf.state = "idle";
            }
        }
        bool IsOnStep()
        {
            int heroBottom = hero.y + hero.h;
            int heroRight = hero.x + hero.w - 100;
            int heroLeft = hero.x + 100;
            for (int i = 0; i < steps.Count; i++)
            {
                int stepTop = steps[i].y;
                int stepLeft = steps[i].x;
                int stepRight = steps[i].x + steps[i].w;
                if (heroRight > stepLeft && heroLeft < stepRight)
                {
                    if (heroBottom >= stepTop &&
                        heroBottom <= stepTop + heroSpeed * 2)
                    {
                        hero.y = stepTop - hero.h;
                        jumpCount = -1;
                        this.Text = "AZA";
                        return true;
                    }
                }
            }
            return false;
        }

        void move_hero()
        {
            if (isJumping)
            {
                change_jump(hero);
                counterjump++;
                if (counterjump <= 10)
                {
                    hero.y -= heroSpeed*2;
                    if (hero.direction == "R")
                        hero.x += 5;
                    else
                        hero.x -= 5;
                }
                else if (counterjump <= 20)
                {
                    if (!IsOnStep())
                    {
                        hero.y += heroSpeed * 2;
                        if (hero.direction == "R")
                            hero.x += 5;
                        else
                            hero.x -= 5;
                    }
                }
                else
                {
                    isJumping = false;
                    counterjump = 0;
                    hero.state = "idle";
                }
            }
            else
            {
                if (hero.y + hero.h < Ground)
                {
                    if (hero.state != "climb" && !IsOnStep())
                    {
                        hero.y += heroSpeed * 2;
                        hurt_distnce++;
                        if (hero.direction == "R")
                            hero.x += 5;
                        else
                            hero.x -= 5;
                        if (hero.x >= 0 && hero.x < 150  && !ON_level_3 && Laddersetuped)   
                        {
                            HandleScrollD(heroSpeed * 2);
                        }
                    }
                    //if (hero.y + hero.h >= Ground)
                    //{
                    //    hero.state = "idle";
                    //}
                }
                else
                {
                    if (hurt_distnce > 12)
                    {
                        hurt_distnce = 0;
                        hero.state = "damage";
                        phframe(hero);
                    }
                    hero.y = Ground - hero.h;

                    jumpCount = 0;
                }
            }

            for (int i = 0; i < hero.Bullets.Count; i++)
            {
                int space = 500;
                if (hero.Bullets[i].state == 0)
                {
                    if (hero.Bullets[i].dir == 1)
                    {
                        hero.Bullets[i].x += 30;
                    }
                    else if (hero.Bullets[i].dir == -1)
                    {
                        hero.Bullets[i].x -= 30;
                    }
                    else if (hero.Bullets[i].dir == -2)
                    {
                        hero.Bullets[i].y -= 20;
                        hero.Bullets[i].x -= 30;
                    }
                    else if (hero.Bullets[i].dir == 2)
                    {
                        hero.Bullets[i].y -= 20;
                        hero.Bullets[i].x += 30;
                    }
                    hero.Bullets[i].valid += 30;
                    for (int j = 0; j < Enemys.Count; j++)
                    {
                        if (Enemys[j].state != "Dead" && !Enemys[j].remove)
                        {
                            directHit(i, j);
                        }
                    }

                    if (hero.Bullets[i].valid >= space)
                    {
                        hero.Bullets[i].state = -1;
                    }
                    int framesCount = hero.fire_Bullet;
                    int step = space / framesCount;

                    hero.Bullets[i].Bullet_num = hero.Bullets[i].valid / step;
                }
            }

            if (hero.state == "Shot1" || hero.state == "Shot")
            {
                change_hero_frame_Shot1(hero);
            }
            else if (hero.state == "Shot2")
            {
                change_hero_frame_Shot2(hero);
            }
            else if (hero.state == "damage")
            {
                change_damage(hero);
            }

        }

        void directHit(int i, int j)
        {
            if (hero.Bullets[i].state == -1)
                return;

            bool hitX =
                hero.Bullets[i].x + hero.Bullets[i].w >= Enemys[j].x &&
                hero.Bullets[i].x <= Enemys[j].x + Enemys[j].w;

            bool hitY =
                hero.Bullets[i].y + hero.Bullets[i].h >= Enemys[j].y &&
                hero.Bullets[i].y <= Enemys[j].y + Enemys[j].h;

            if (hitX && hitY)
            {
                hero.Bullets[i].state = -1;

                if (Enemys[j] != engu  && (Enemys[j] != Hell) &&  (Enemys[j] != toon))
                {
                    Enemys[j].state = "damage";
                    
                }
                phframe(Enemys[j]);

            }
        }
        void direcsingletHit( int j)
        {
            if (hero.singleBullet.state == -1)
                return;

            bool hitX =
                hero.singleBullet.x + hero.singleBullet.w >= Enemys[j].x &&
                hero.singleBullet.x <= Enemys[j].x + Enemys[j].w;

            bool hitY =
                hero.singleBullet.y + hero.singleBullet.h >= Enemys[j].y &&
                hero.singleBullet.y <= Enemys[j].y + Enemys[j].h;

            if (hitX && hitY)
            {
                hero.singleBullet.state = -1;

                if (Enemys[j] != engu)
                {
                    Enemys[j].state = "damage";
                }
                if (Enemys[j] == dragon)
                {
                    go_dragon = true;
                    dragon.direction = "R";
                }
                phframe(Enemys[j]);

            }
        }

        void Move_Elvetor()
        {
            int screenCenterY = this.ClientSize.Height / 3 + 50;

            if (hero.x >= Elvetor.x - 200 && !heroToElvetor)
            {
                hero.x = Elvetor.x;
                heroToElvetor = true;
            }

            if (!heroToElvetor)
            {
                return;
            }

            if (_3_scroll_h + 30 > 0)
            {
                _3_scroll_h -= 10;

                back_ground.Src.Y -= 10;
            }
            else
            {
                show_half_level1 = false;
                heroToElvetor = false;
                medusa.Called = true;
                lizard.Called = true;
                calledelevetor = false;
                level++;
                Ground = hero.y + hero.h;

            }
        }
        bool iftouch(normal_img actor)
        {
            return actor.x < hero.x + hero.w - 80 &&
                   actor.x + actor.w > hero.x &&
                   actor.y < hero.y + hero.h &&
                   actor.y + actor.h > hero.y;
        }

        void move_engu()
        {
            if (engu.state == "Dead") return;

            engu.timer++;
            if (engu.timer % 10 == 0 )
            {
                if (engu.x >= hero.x + 100)
                {
                    engu.state = "run";
                }
                else
                {
                    engu.state = "return";
                }
                if (engu.distance >= 200)
                {
                    engu_Bulletcreate();
                    engu.distance = 0;
                }
            }

            if (engu.state == "run")
            {
                engu.x -= 10;
                engu.actor_hp.x -= 10;

                engu.distance += 10;
                change_hero_frame_run(engu);            
            }
            if (engu.state == "return")
            {
                engu.x += 20;
                engu.actor_hp.x += 20;

                engu.distance += 10;
                change_hero_frame_run(engu);
            }
            engu_Bulletshurt();
        }


        void engu_Bulletcreate()
        {
            engu.state = "Shot1";
            change_hero_frame_Shot1(engu);          
            engu.Bullets[engu.num_bullets].state = 0;
            engu.Bullets[engu.num_bullets].x = engu.x;
            engu.Bullets[engu.num_bullets].y = engu.y + 125;
            engu.Bullets[engu.num_bullets].w = 50;
            engu.Bullets[engu.num_bullets].h = 50;
            engu.Bullets[engu.num_bullets].dir = -1;
            engu.num_bullets++;
            if (engu.num_bullets >= 10)
            {
                engu.num_bullets = 0;
            }
        }
        void engu_Bulletshurt()
        {
            for (int i = 0; i < engu.Bullets.Count; i++)
            {
                if (engu.Bullets[i].state == 0)
                {
                    engu.Bullets[i].x -= 20;

                    if (istouch(i, engu))
                    {
                        engu.Bullets[i].state = -1;
                        hero.state = "damage";
                        phframe(hero);
                    }
                }
                if (engu.Bullets[i].x < 0)
                    engu.Bullets[i].state = -1;
            }
        }
        bool istouch(int i  , actorimg actor)
        {
            int frontSpace = 40;
            if (
                actor.Bullets[i].x < hero.x + hero.w - frontSpace &&
                actor.Bullets[i].x + actor.Bullets[i].w > hero.x &&
                actor.Bullets[i].y < hero.y + hero.h &&
                actor.Bullets[i].y + actor.Bullets[i].h > hero.y)
            {
                return true;
            }
            
                return false;

        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            introo = false;
            if (e.KeyCode == Keys.Q)
            {
                //GoToFinalBoss = true;
                //phframe(hero);
            }
            if (e.KeyCode == Keys.X && !locked && !heroToElvetor)
            {
                hero.state = "Shot2";
                hero.Bullets[hero.num_bullets].w = 80;
                hero.Bullets[hero.num_bullets].h = 80;

                hero.Bullets[hero.num_bullets].y = hero.y;
                if (hero.direction == "R")
                {
                    hero.Bullets[hero.num_bullets].x = hero.x + (hero.w);
                    hero.Bullets[hero.num_bullets].dir = 2;
                }
                else
                {
                    hero.Bullets[hero.num_bullets].dir = -2;
                    hero.Bullets[hero.num_bullets].x = hero.x - (hero.w);
                }
                hero.num_bullets++;
                if (hero.num_bullets >=99)
                {
                    hero.num_bullets = 0;
                }
            }

            if (e.KeyCode == Keys.Right && !heroToElvetor && !locked)
            {
                hero.direction = "R";
                hero.state = "walk";
                if (hellcold && Hell.state != "Dead" )
                {
                    if (hero.x + hero.w < Hell.x + 30)
                    {
                        HandleScrollR(heroSpeed);
                    }
                }
                else
                {
                    HandleScrollR(heroSpeed);
                }
                change_hero_frame(hero);
            }
            if (e.KeyCode == Keys.D && !heroToElvetor && !locked)
            {
                hero.state = "run";
                hero.direction = "R";
                if (hellcold && Hell.state != "Dead")
                {
                    if (hero.x + hero.w < Hell.x + 30)
                    {
                        HandleScrollR(heroSpeedrun);
                    }
                }
                else
                {
                    HandleScrollR(heroSpeedrun);
                }
                change_hero_frame_run(hero);
            }

            if (e.KeyCode == Keys.Enter && jumpCount < 2 && !locked && !heroToElvetor)
            {
                if (hero.x + hero.w + 20 < this.Width && hero.direction == "R")
                {
                    isJumping = true;
                    counterjump = 0;
                    jumpCount++;
                    hero.state = "jump";
                }
                if (hero.x - 20 > 0 && hero.direction == "L")
                {
                    isJumping = true;
                    counterjump = 0;
                    jumpCount++;
                    hero.state = "jump";
                }
            }
            if (e.KeyCode == Keys.Up && !locked && !ON_level_3 && Laddersetuped)
            {
                if (hero.x <=0  && hero.direction=="L")
                {
                    change_climb(hero);
                    int diff = 50;
                    OneLadder currentLadder = ladders[0];

                    if (hero.y + hero.h - diff > currentLadder.y)
                    {
                        hero.state = "climb";
                        hero.y -= 20;
                        HandleScrollU(20);
                    }
                    else
                    {
                        hero.state = "idle";
                        ON_level_3 = true;
                        ladders[0].ishere = false;
                        hero.direction = "R";
                        back_ground.Src.Y = 0;
                        back_ground.Src.Height -= 100;
                        hero.y += 110-55 + hero.h;
                        for (int i = 0; i < ladders.Count; i++)
                        {
                            ladders[i].y += 250;
                        }
                       
                        level++;
                    }
                    
                }
            }
            if (!heroToElvetor && !locked)
            {
                INLA = true;
            }
            if (e.KeyCode == Keys.A && !heroToElvetor && !locked )
            {
                if (hero.x <= 0)
                {
                    return;
                }
                    hero.state = "run";
                hero.direction = "L";
                change_hero_frame_run(hero);
                HandleScrollL(heroSpeedrun);
            }
            if (e.KeyCode == Keys.Left && !locked && !heroToElvetor  )
            {
                if (hero.x <= 0)
                {
                    return;
                }
                hero.direction = "L";
                hero.state = "walk";
                change_hero_frame(hero);
                HandleScrollL(heroSpeed);
            }
            if (e.KeyCode == Keys.Down && !locked && !ON_level_3  && Laddersetuped )
            {
                if (hero.x <= 0 && hero.direction=="L")
                {
                    change_climb(hero);
                    int diff = 55;
                    OneLadder currentLadder = ladders[3];

                    if (hero.y + hero.h - diff   <=  currentLadder.y + currentLadder.h)
                    {
                        hero.state = "climb";
                        hero.y += 20;
                        HandleScrollD(20);
                    }        
                }
            }


            if (e.KeyCode == Keys.F && !locked)
            {
                if (hero.singleBullet.state == -1)
                {
                    from_f = true;
                    hero.state = "Shot";
                    hero.singleBullet.valid = 0;
                    hero.singleBullet.w = 50;
                    hero.singleBullet.h = 50;
                    hero.singleBullet.y = hero.y + (hero.h / 2) - 20;
                    if (hero.direction == "R")
                    {
                        hero.singleBullet.x = hero.x + (hero.w);
                        hero.singleBullet.dir = 1;
                    }
                    else
                    {
                        hero.singleBullet.dir = -1;
                        hero.singleBullet.x = hero.x;
                    }
                }
            }
            if (e.KeyCode == Keys.Space && !locked)
            {
                hero.state = "Shot1";
                hero.Bullets[hero.num_bullets].w = 80;
                hero.Bullets[hero.num_bullets].h = 80;
                hero.Bullets[hero.num_bullets].y = hero.y + (hero.h / 2) - 50;
                if (hero.direction == "R")
                {
                    hero.Bullets[hero.num_bullets].x = hero.x + (hero.w);
                    hero.Bullets[hero.num_bullets].dir = 1;
                }
                else
                {
                    hero.Bullets[hero.num_bullets].dir = -1;
                    hero.Bullets[hero.num_bullets].x = hero.x;
                }

                hero.num_bullets++;
                if (hero.num_bullets == 100)
                {
                    hero.num_bullets = 1;
                }
            }
        }

        void HandleScrollR(int HSpeed)
        {
            int maxScroll = back_ground.img.Width - back_ground.Src.Width;
            int halfScroll = maxScroll / 2;
            screenMiddle = this.Width / 2;

            if (hero.x < screenMiddle)
            {
                if (hero.x + hero.w < this.Width)
                    hero.x += HSpeed;
                return;
            }
            if (!freearea)
            {
                if (hero.x + hero.w < this.Width)
                    hero.x += HSpeed;
                return;
            }
            if (back_ground.Src.X < maxScroll)
            {
                back_ground.Src.X += HSpeed;

                if (back_ground.Src.X > maxScroll)
                    back_ground.Src.X = maxScroll;
            }
            else
            {
                scrollhalfone = true;
                if (Hell.state =="Dead" && toon.state == "Dead")
                {
                    finalBart = true;
                }
                if (hero.x + hero.w < this.Width)
                    hero.x += HSpeed;
                show_half_level1 = true;
                show_half_level1 = true;
            }
        }
        void HandleScrollU(int VSpeed)
        {
            int maxScroll = back_ground.img.Height - back_ground.Src.Height;
            int halfScroll = maxScroll / 2;
            screenMiddle = this.Height / 2;

            if (back_ground.Src.Y > 0)
            {
                back_ground.Src.Y -= VSpeed;
                for (int i = 0; i < ladders.Count; i++)
                {
                    ladders[i].y += (VSpeed * 2) + 5;
                }
                if (back_ground.Src.Y < 0)
                    back_ground.Src.Y = 0;
            }

        }
        void HandleScrollD(int VSpeed)
        {
            int maxScroll = back_ground.img.Height - back_ground.Src.Height;
            screenMiddle = this.Height / 2;

            if (back_ground.Src.Y < maxScroll)
            {
                back_ground.Src.Y += VSpeed;

                for (int i = 0; i < ladders.Count; i++)
                {
                    ladders[i].y -= (VSpeed * 2) + 3;
                }
               
                if (back_ground.Src.Y > maxScroll)
                {
                    back_ground.Src.Y = maxScroll;
                }
            }
        }


        void HandleScrollL(int HSpeed)
        {
            int minScroll = 0;
            screenMiddle = this.Width / 2;
            if (hero.x > screenMiddle)
            {
                if (hero.x > 0)
                {
                    hero.x -= HSpeed;
                }
                return;
            }
            if (!freearea || calledelevetor)       
            {
                if (hero.x > 0)
                {
                    hero.x -= HSpeed;
                }
                return;
            }
            if (back_ground.Src.X > minScroll && !finalBart)
            {
                back_ground.Src.X -= HSpeed;

                if (back_ground.Src.X < minScroll)
                    back_ground.Src.X = minScroll;

            }
            else
            {
                if (medusa.state == "Dead")
                {
                    scrollhalftwo = true;
                }
                if (lizard.state == "Dead")
                {
                    End_Level_Two = true;
                }
                if (hero.x > 0)
                {
                    hero.x -= HSpeed;
                }
            }
        }

        void introdutionframe()
        {
            Intro.imgf++;
            if (Intro.imgf >= 150)
            {
                introo = false;
                Intro.imgf = 0;
            }
        }
        void GameOverframe()
        {
            gameover.imgf++;
            if (gameover.imgf >= 46)
                gameover.imgf = 0;
        }
        void GameYOUWIN()
        {
           youwin.imgf++;
            if (youwin.imgf >= 28)
                youwin.imgf = 0;
        }

        void change_hero_frame(actorimg actor)
        {
            if (actor.direction == "R")
            {
                actor.indimg++;
                if (actor.indimg >= actor.actor_walk_frame)
                    actor.indimg = 0;
            }
            else
            {
                actor.findimg++;
                if (actor.findimg >= actor.actor_walk_frame)
                    actor.findimg = 0;
            }
        }

        void change_hero_frame_idel(actorimg actor)
        {
            if (actor.direction == "R")
            {
                actor.idel_num++;
                if (actor.idel_num >= actor.actor_walk_frame_Idle)
                    actor.idel_num = 0;
            }
            else
            {
                actor.fidel_num++;
                if (actor.fidel_num >= actor.actor_walk_frame_Idle)
                    actor.fidel_num = 0;
            }
        }

        void change_hero_frame_Dead(actorimg actor)
        {
            if (actor.direction == "R")
            {
                actor.Dead_num++;
                if (actor.Dead_num >= actor.actor_frame_Dead)
                {
                    if (ct_n_life == -1)
                    {
                        actor.Dead_num = actor.actor_frame_Dead - 1;
                        end_game = true;
                        t.Stop();
                        SetupGameOver();
                        t2.Start();
                        
                    }
                    else
                    {
                        Heart[ct_n_life].frame_heart = 1;
                        ct_n_life--;
                        actor.Dead_num = 0;
                        actor.actor_hp.hpnum = 0;
                        actor.state = "idle";
                    }
                }
            }
            else
            {
                actor.fDead_num++;
                if (actor.fDead_num >= actor.actor_frame_Dead)
                {
                    if (ct_n_life == -1)
                    {
                        actor.fDead_num = actor.actor_frame_Dead - 1;
                        end_game = true;
                        t.Stop();
                        SetupGameOver();
                        t2.Start();

                    }
                    else
                    {
                        Heart[ct_n_life].frame_heart = 1;
                        actor.fDead_num = 0;
                        actor.actor_hp.hpnum = 0;
                        actor.state = "idle";
                        ct_n_life--;
                    }
                }
            }
        }

        void change_e_frame_Dead(actorimg actor)
        {
            if (actor.direction == "R")
            {
                actor.Dead_num++;
                if (actor.Dead_num >= actor.actor_frame_Dead)
                {  
                    if (actor == medusa)
                    {
                        actor.remove = true;
                       
                    }
                    actor.Dead_num = 0;
                    actor.remove = true;

                }
            }
            else
            {
                actor.fDead_num++;
                if (actor.fDead_num >= actor.actor_frame_Dead)
                {
                    actor.fDead_num = 0;
                    actor.remove = true;
                    if (actor == medusa)
                    {
                        actor.remove = true;

                    }

                }
            }
        }

        void change_hero_frame_Shot1(actorimg actor)
        {
            if (actor.direction == "R")
            {
                actor.shot_1_num++;
                if (actor.shot_1_num >= actor.actor_walk_frame_shot1)
                {
                    if (actor == medusa)
                    {
                        ShootSnake();
                    }
                    if (actor == hero && from_f)
                    {
                        hero.singleBullet.state = 0;

                    }
                    else if (actor == hero)
                    {

                        if (hero.num_bullets != 0)
                        {
                            hero.Bullets[hero.num_bullets - 1].state = 0;
                        }
                        else
                        {
                            hero.Bullets[hero.num_bullets].state = 0;

                        }
                    }
                    actor.shot_1_num = 0;
                    if (actor == Hell)
                    {
                        hellfinalattck++;
                        call_skill();
                    }
                    actor.state = "idle";
                    if (actor == Wolf)
                    {
                        hero.state = "damage";
                        phframe(hero);
                        actor.state = "return";
                    }
                    if (actor == dragon)
                    {
                        dragon.timer = 0;
                    }
                }
            }
            else
            {
                actor.fshot_1_num++;
                if (actor.fshot_1_num >= actor.actor_walk_frame_shot1)
                {
                    if (actor == medusa)
                    {
                        ShootSnake();
                    }
                    if (actor == hero && from_f)
                    {
                        hero.singleBullet.state = 0;
                    }
                    else
                    {
                        if (actor == hero)
                        {

                            if (hero.num_bullets != 0)
                            {
                                hero.Bullets[hero.num_bullets - 1].state = 0;
                            }
                            else
                            {
                                hero.Bullets[hero.num_bullets].state = 0;

                            }
                        }
                    }
                    actor.fshot_1_num = 0;
                    actor.state = "idle";
                    if (actor == Wolf)
                    {
                        hero.state = "damage";
                        phframe(hero);
                        actor.state = "return";
                    }
                }
            }
        }

        void change_hero_frame_Shot2(actorimg actor)
        {
            if (actor.direction == "R")
            {
                actor.shot_2_num++;
                if (actor.shot_2_num >= actor.actor_walk_frame_shot2)
                {
                    if (actor == hero)
                    {
                        if (hero.num_bullets != 0)
                        {
                            hero.Bullets[hero.num_bullets - 1].state = 0;
                        }
                        else
                        {
                            hero.Bullets[hero.num_bullets].state = 0;

                        }
                    }
                    actor.shot_2_num = 0;
                    actor.state = "idle";
                    if (actor == Wolf)
                    {
                        hero.state = "damage";
                        phframe(hero);
                        actor.state = "return";
                    }
                }
            }
            else
            {
                actor.fshot_2_num++;
                if (actor.fshot_2_num >= actor.actor_walk_frame_shot2)
                {
                    if (hero.num_bullets != 0)
                    {
                        hero.Bullets[hero.num_bullets - 1].state = 0;
                    }
                    else
                    {
                        hero.Bullets[hero.num_bullets].state = 0;

                    }
                    actor.fshot_2_num = 0;
                    actor.state = "idle";
                }
            }
        }

        void change_hero_frame_run(actorimg actor)
        {
            if (actor.direction == "R")
            {
                actor.run_img++;
                if (actor.run_img >= actor.actor_walk_frame_run)
                    actor.run_img = 0;
            }
            else
            {
                actor.frun_img++;
                if (actor.frun_img >= actor.actor_walk_frame_run)
                    actor.frun_img = 0;
            }
        }
        void change_dircet_Laser()
        {
            dLaser.dircet_num++;
            if (dLaser.dircet_num >= 4)
                dLaser.dircet_num = 0;
        }

        void change_damage(actorimg actor)
        {
            actor.state = "idle";
            if (actor.direction == "R")
            {
                actor.ndamage++;
                if (actor.ndamage >= actor.actor_damage_n_frames)
                {
                    actor.ndamage = 0;
                    if (actor == dragon)
                    {
                        dragon.state = "Shot1";
                    }
                }
            }
            else
            {
                actor.nfdamage++;
                if (actor.nfdamage >= actor.actor_damage_n_frames)
                {
                    actor.nfdamage = 0;
                }
            }
            if (actor == medusa)
            {
                medusa.state = "Shot1";
            }
        }

        void change_climb(actorimg actor)
        {
            if (actor.direction == "R")
            {
                actor.nclimb++;
                if (actor.nclimb >= actor.actor_nclimb_frames)
                {
                    actor.nclimb = 0;
                    hero.state = "idle";
                }
            }
            else
            {
                actor.nfclimb++;
                if (actor.nfclimb >= actor.actor_nclimb_frames)
                {
                    actor.nfclimb = 0;
                    hero.state = "idle";
                }
            }
        }
        void change_jump(actorimg actor)
        {
            if (actor.direction == "R")
            {
                actor.nJump++;
                if (actor.nJump >= actor.Jump_frames)
                {
                    actor.nJump = 0;
                    //hero.state = "idle";
                }
            }
            else
            {
                actor.nfJump++;
                if (actor.nfJump >= actor.Jump_frames)
                {
                    actor.nfJump = 0;
                    //hero.state = "idle";
                }
            }
        }

        void phframe(actorimg actor)
        {
                actor.actor_hp.hpnum++;
            if (actor.actor_hp.hpnum >= actor.actor_Ph_num_frames)
            {
                actor.state = "Dead";
                if (actor == hero)
                {
                    while (actor.state == "Dead" && !end_game)
                    {
                        change_hero_frame_Dead(hero);
                    }
                }
                else
                {
                    actor.actor_hp.hpnum = 0;
                }
                if (actor == toon)
                {
                    toon.remove = true;
                }
                if (actor != hero)
                {
                    enemiesKilled++;
                    score += 10;
                }
                if (actor == Wolf)
                {
                    calledelevetor = true;
                }
            }
        }

        void changefireFrame(int k, actorimg actor)
        {
            actor.Bullets[k].Bullet_num++;
            if (actor.Bullets[k].Bullet_num >= actor.fire_Bullet)
            {
                actor.Bullets[k].Bullet_num = 0;
                if (actor == medusa)
                {
                    actor.Bullets[k].state = -1;
                    locked = false;

                }
            }
        }


        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            DrawDBuffer(e.Graphics);
        }
        /*drawsc*/
        void Drawscene(Graphics g)
        {
            g.Clear(Color.Wheat);
            if (GoToFinalBoss)
            {                                         
                youwin.Draw(g);
            }
            else
            {

                if (introo)
                {
                    Intro.Draw(g);
                    return;
                }
                if (!GoToFinalBoss)
                {
                    back_ground.drawmyimg(g);
                }
                for (int i = 0; i < 3; i++)
                {
                    Heart[i].drawmyheart(g);
                }

                if (Spaceship.create)
                {
                    Spaceship.drawmystep(g);
                }

                if (HP_Bonus.create)
                {
                    HP_Bonus.drawmystep(g);
                }
                if (HeartBouns.create)
                {
                    HeartBouns.drawmystep(g);
                }
                if (Damage_Bonus.create)
                {
                    Damage_Bonus.drawmystep(g);
                }
                if (FinalKey.create)
                {
                    FinalKey.drawmystep(g);
                }
                if (GoToFinal)
                {
                    finalGate.drawmygate(g);
                    if (calledlaser)
                    {
                        dLaser.Draw(g);
                        createdLaser.drawmystep(g);
                    }
                }
                else
                {
                    for (int i = 0; i < steps.Count; i++)
                    {
                        steps[i].Draw(g);
                    }
                    for (int i = 0; i < traps.Count; i++)
                    {
                        traps[i].drawmystep(g);
                    }
                }
                for (int i = 0; i < Rockets.Count; i++)
                {
                    if (!Rockets[i].remove && RocketSetuped && medusa.state != "Dead")
                    {
                        if (Rockets[i].state == "f")
                        {

                            Rockets[i].Drawfly(g);
                        }
                        else
                        {
                            Rockets[i].DrawExplosion(g);

                        }
                    }
                }
                drawScoreBoard(g);
                if (End_Level_Two && !ON_level_3)
                {
                    for (int i = 0; i < ladders.Count; i++)
                    {
                        ladders[i].Draw(g);
                    }
                }
                hero.actor_hp.drawph(g);
                if (calledelevetor)
                {
                    Elvetor.Draw(g);
                }
                if (hero.state == "walk")
                {
                    if (hero.direction == "R")
                        hero.drawmyactor(g);
                    else
                        hero.drawfmyactor(g);
                }
                else if (hero.state == "idle")
                {
                    if (hero.direction == "R")
                        hero.drawhero_idel(g);
                    else
                        hero.drawhero_fidel(g);
                }
                else if (hero.state == "jump")
                {
                    if (hero.direction == "R")
                        hero.drawJump(g);
                    else
                        hero.drawfJump(g);
                }
                else if (hero.state == "run")
                {
                    if (hero.direction == "R")
                        hero.drawrunactor(g);
                    else
                        hero.drawfrunactor(g);
                }

                else if (hero.state == "Dead")
                {
                    if (hero.direction == "R")
                        hero.drawhero_dead(g);
                    else
                        hero.drawhero_fdead(g);
                }
                else if (hero.state == "Shot1" || hero.state == "Shot")
                {
                    if (hero.direction == "R")
                        hero.drawhero_shot_1(g);
                    else
                        hero.drawhero_fshot_1(g);
                }
                else if (hero.state == "Shot2")
                {
                    if (hero.direction == "R")
                    {
                        hero.drawhero_shot_2(g);
                    }
                    else
                    {
                        hero.drawhero_fshot_2(g);
                    }
                }
                else if (hero.state == "Shot3")
                {
                    if (hero.direction == "R")
                    {
                        hero.drawhero_shot_3(g);
                    }
                    else
                    {
                        hero.drawhero_fshot_3(g);
                    }
                }
                else if (hero.state == "damage")
                {
                    if (hero.direction == "R")
                        hero.drawactordamage(g);
                    else
                        hero.drawactorfdamage(g);
                }
                else if (hero.state == "climb")
                {
                    if (hero.direction == "R")
                        hero.drawactorclimb(g);
                    else
                        hero.drawactorfclimb(g);
                }


                for (int i = 0; i < hero.Bullets.Count; i++)
                {
                    if (hero.Bullets[i].state != -1)
                    {
                        hero.Bullets[i].drawBullet(g);
                    }
                }
                //////////////
                for (int i = 0; i < Enemys.Count; i++)
                {
                    actorimg ptr = Enemys[i];

                    if (ptr.state != "Dead")
                    {
                        ptr.actor_hp.drawph(g);
                    }
                    if (ptr.state == "idle")
                    {
                        if (ptr.direction == "R")
                            ptr.drawhero_idel(g);
                        else
                            ptr.drawhero_fidel(g);
                    }
                    else if (ptr.state == "walk")
                    {
                        if (ptr.direction == "R")
                            ptr.drawmyactor(g);
                        else
                            ptr.drawfmyactor(g);
                    }
                    else if (ptr.state == "Shot1")
                    {
                        if (ptr.direction == "R")
                            ptr.drawhero_shot_1(g);
                        else
                            ptr.drawhero_fshot_1(g);

                    }
                    else if (ptr.state == "Shot2")
                    {
                        if (ptr.direction == "R")
                            ptr.drawhero_shot_2(g);
                        else
                            ptr.drawhero_fshot_2(g);

                    }
                    else if (ptr.state == "damage")
                    {
                        if (ptr.direction == "R")
                            ptr.drawactordamage(g);
                    }
                    else if (ptr.state == "run")
                    {
                        if (ptr.direction == "R")
                            ptr.drawrunactor(g);
                        else
                            ptr.drawfrunactor(g);
                    }
                    else if (ptr.state == "return")
                    {
                        if (ptr.direction == "R")
                            ptr.drawrunactor(g);
                        else
                            ptr.drawfrunactor(g);
                    }
                    else if (ptr.state == "blast")
                    {
                        if (ptr.direction == "R")
                        {
                            ptr.drawhero_idel(g);
                        }
                    }

                    else if (ptr.state == "Dead" && ptr.remove == false)
                    {
                        ptr.drawhero_dead(g);
                    }
                    for (int k = 0; k < ptr.Bullets.Count; k++)
                    {
                        if (ptr.Bullets[k].state != -1)
                        {
                            ptr.Bullets[k].drawBullet(g);
                        }
                    }
                }
                if (hero.singleBullet.state == 0)
                {
                    hero.singleBullet.drawSingleBullet(g);
                }
                if (end_game)
                {
                    gameover.Draw(g);
                    drawScoreBoard(g); 
                }
            }
        }

        void drawScoreBoard(Graphics g)
        {
            Rectangle boardRect = new Rectangle(scoreBoardX, scoreBoardY, boardWidth, boardHeight);

            SolidBrush bgBrush = new SolidBrush(Color.FromArgb(180, 0, 0, 0));
            g.FillRectangle(bgBrush, boardRect);

            Pen borderPen = new Pen(Color.Gold, 3);
            g.DrawRectangle(borderPen, boardRect);

            Font titleFont = new Font("Segoe UI Black", 20, FontStyle.Bold);
            Font infoFont = new Font("Segoe UI", 16, FontStyle.Bold);

            int paddingX = scoreBoardX;
            int startY = scoreBoardY - 10;
            int lineHeight = 20;
            ScoreBoard.drawmystep(g);

            titleScore.drawmystep(g);
            g.DrawString("SCORE   BOARD", titleFont, Brushes.Black, paddingX, startY);

            g.DrawString("Score : " + score, infoFont, Brushes.LightGreen,
                         paddingX, startY + lineHeight * 2 + 10);

            g.DrawString("Enemies : " + enemiesKilled, infoFont, Brushes.Orange,
                         paddingX, startY + lineHeight * 3 + 20);

            g.DrawString("Level : " + level, infoFont, Brushes.Cyan,
                         paddingX, startY + lineHeight * 4 + 30);
        }

        void DrawDBuffer(Graphics g)
        {
            Graphics g2 = Graphics.FromImage(off_image);
            Drawscene(g2);
            g.DrawImage(off_image, 0, 0);
        }
        /*fload*/
        void createH()
        {
            int xx = 1500;
            for (int i =1; i<= 3; i++)
            {
                normal_img H = new normal_img();
                H.x = xx;
                xx += 60;
                H.y = 20;
                H.w = 50;
                H.h = 50;
               
                H.heartimgs.Add(new Bitmap("f.png"));
                H.heartimgs.Add(new Bitmap("e.png"));
                
                Heart.Add(H);
            }
        }
        void updateSpaceship()
        {
            int speedX = 30;
            int speedY = 20;

            if (Spaceship.spaceshipState == 0)
            {
                Spaceship.x -= speedX;

                if (Spaceship.x <= this.Width / 2 - Spaceship.w / 2)
                {
                    Spaceship.spaceshipState = 1;
                }
            }

            else if (Spaceship.spaceshipState == 1)
            {
                Spaceship.y += speedY;

                if (Spaceship.y >= this.Height / 2 - Spaceship.h / 2)
                {
                    Spaceship.spaceshipState = 2;
                }
            }

            else if ( Spaceship.spaceshipState == 2)
            {
                call_hell();
                Spaceship.spaceshipState = 3;
            }

            else if (Spaceship.spaceshipState == 3)
            {
                Spaceship.x -= speedX;

                if (Spaceship.x > this.Width)
                {
                    Spaceship.create = false;
                }
            }
        }

        void createSpaceship()
        {
            Spaceship.img = new Bitmap("Spaceship .png");
            Spaceship.x = this.Width;
            Spaceship.y = 250;
            Spaceship.w = 300;
            Spaceship.h = 100;
            Spaceship.create = true;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            off_image = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
            SetupYOUWIN();
            Introduction();
            createSpaceship();
            createH();
            Bitmap img_ = new Bitmap("back_ground/game" + ".jpg");
            setupBoard();
            Bouns();
            Bitmap img_Elvetor = new Bitmap("elvetor2.png");
            Elvetor.x = this.Width - img_Elvetor.Width;
            Elvetor.h = 200;
            Elvetor.w = 200;
            Elvetor.y = this.Height - Elvetor.h - 100;
            Elvetor.img = img_Elvetor;

            scroll_h = img_Elvetor.Height;
            _3_scroll_h = scroll_h / 3;

            back_ground.Src.X = 0;
            back_ground.Src.Y = 550;
            back_ground.Src.Width = img_.Width - 550;
            back_ground.Src.Height = img_.Height - 550;

            back_ground.Dest.X = 0;
            back_ground.Dest.Y = 0;
            back_ground.Dest.Width = this.ClientSize.Width;
            back_ground.Dest.Height = this.ClientSize.Height;
            back_ground.img = img_;
            hero_setup();
            flop_hero();
            Ground = hero.y + hero.h;
            //setup_Ladder();
            engu_setup();
            int[] engu = { 1, 2, 3, 4, 5, 6, 8 };
            emeny_setup("level_1_Enemy/engu/", engu, number_enemys);


        }

        void move_skill()
        {
            if (!tooncaled) return;
            if (toon.state == "Dead") return;
            
            int dist = toon.x - hero.x;


            if (dist > 100)
            {
                toon.state = "walk";
                toon.x -= 10;
                toon.actor_hp.x = toon.x;
            }
            else if (dist < 0)
            {
                dist = hero.x - toon.x;

                toon.state = "walk";
                toon.x += 10;
                toon.actor_hp.x = toon.x;
            }
            else
            {
                attackTimer++;
                toon.state = "walk";
                if (attackTimer % 5 == 0)
                {
                     toon.state = "Shot1";
                    if (hero.x < toon.x)
                    {
                        phframe(hero);
                    }
                    attackTimer = 0;
                }

            }
          
        }
        void Skil_setup()
        {
            tooncaled = true;
            toon.actor_walk_frame_shot1 = 4;
            toon.actor_frame_Dead = 4;
            toon.actor_Ph_num_frames = 6;
            toon.actor_walk_frame_Idle = 3;
            toon.actor_walk_frame = 6;
            toon.actor_Ph_num_frames = 6;

            toon.x = Hell.x;
            toon.w = 100;
            toon.h = 100;
            toon.y = Ground - toon.h;

            toon.actor_hp.x = toon.x;
            toon.actor_hp.y = toon.y - 50;
            toon.actor_hp.w = 100;
            toon.actor_hp.h = 50;
            Enemys.Add(toon);
        }
        void call_skill()
        {
            Skil_setup();
            int[] skill = { 1, 2,5, 4, 4, 7 };
            emeny_setup("level_1_Enemy/Skil/", skill, number_enemys);
        }
        void calllizard()
        {
            Calledlizard = true;
            int[] lizard = { 0, 1, 7, 9, 2, 11, 8, 10, 4, 5 };
            lizard_setup();
            emeny_setup("level_1_Enemy/lizard/", lizard, number_enemys);
        }
        void setupdLaser()
        {
            calledlaser = true;
            dLaser.canDraw = true;
            Bitmap img_2 = new Bitmap("Laser/direct/crate.png");

            createdLaser.y = y_laser;
            createdLaser.h = 100;
            createdLaser.x = this.Width - (x_laser*5); 
            
            dLaser.y = createdLaser.y + createdLaser.h - 10;
            dLaser.w = 20;
            dLaser.x = createdLaser.x + (createdLaser.w / 2) + (dLaser.w / 2);
            dLaser.h = 650;
            createdLaser.w = 100;
            createdLaser.img = img_2;
            for (int i = 1; i <= 4; i++)
            {
                Bitmap im = new Bitmap("Laser/direct/" + i.ToString() + ".png");
                dLaser.dircet.Add(im);
            }
        }
        void call_wolf()
        {
            CalledWolf = true;
            int[] wolf = { 0, 1, 2,4, 5, 8,9 ,10};
            wolf_setup();
            emeny_setup("level_1_Enemy/wolf/", wolf, number_enemys);
        }

        void call_hell()
        {
            hellcold = true;
            int[] Hell = { 1, 2, 4, 5, 7, 12 };
            Hell_setup();
            emeny_setup("level_1_Enemy/Hell/", Hell, number_enemys);
        }
        void wolf_setup()
        {
            Wolf.state = "idle";
            Wolf.actor_walk_frame_Idle = 1;
            Wolf.actor_damage_n_frames = 2;
            Wolf.actor_frame_Dead = 2;
            Wolf.actor_walk_frame_shot1 = 7;
            Wolf.actor_Ph_num_frames = 6;
            Wolf.x = this.Width - Wolf.w;
            Wolf.y = Ground - Wolf.h;
            Wolf.actor_hp.x = Wolf.x;
            Wolf.actor_hp.y = Wolf.y - 50;
            Wolf.actor_hp.w = 100;
            Wolf.actor_hp.h = 50;
            Enemys.Add(Wolf);
        }
        void engu_setup()
        {
            engu.actor_walk_frame_Idle = 1;
            engu.actor_walk_frame_shot1 = 3;
            engu.actor_walk_frame_run = 8;
            engu.actor_Ph_num_frames = 6;
            engu.actor_frame_Dead = 5;
            engu.fire_Bullet = 1;
            engu.x = 700;
            engu.actor_hp.h = 50;
            engu.y = Ground - engu.h;
            engu.actor_hp.x = engu.x;
            engu.actor_hp.y = engu.y - 50;
            engu.actor_hp.w = 100;

            Enemys.Add(engu);
        }
        void medusa_setup()
        {
            medusa.actor_walk_frame_Idle = 3;
            medusa.actor_walk_frame = 4;
            medusa.actor_walk_frame_shot1 = 6;
            medusa.actor_damage_n_frames = 2;

            medusa.actor_Ph_num_frames = 6;
            medusa.actor_frame_Dead = 6;
            medusa.fire_Bullet = 7;
            medusa.x = 800;
            medusa.y = hero.y - 100;
            medusa.actor_hp.x = medusa.x;
            medusa.actor_hp.y = medusa.y - 50;
            medusa.actor_hp.w = 100;
            medusa.actor_hp.h = 50;

            Enemys.Add(medusa);
        }



        void SetupGameOver ()
        {
            gameover.x = 0;
            gameover.y = 0 ;

            gameover.w = this.Width;
            gameover.h = this.Height;

            for (int i = 1; i <= 46; i++)
            {
                Bitmap img_hero = null;
                if (i<10)
                {
                    img_hero = new Bitmap("gameover/ezgif-frame-00" + i.ToString() + ".png");
                }
                else
                {

                    img_hero = new Bitmap("gameover/ezgif-frame-0" + i.ToString() + ".png");
                }
                gameover.imgs.Add(img_hero);
            }
        }
        void Introduction ()
        {
            Intro.x =  0;
            Intro.y =  0 ;

            Intro.w = this.Width;
            Intro.h = this.Height;

            for (int i = 1; i <= 150; i++)
            {
                if (i < 10)
                {
                    Bitmap img_hero = new Bitmap("intro/ezgif-frame-00" + i.ToString() + ".png");
                    Intro.imgs.Add(img_hero);

                }
                else if (i < 100)
                {
                    Bitmap img_hero = new Bitmap("intro/ezgif-frame-0" + i.ToString() + ".png");
                    Intro.imgs.Add(img_hero);

                }
                else
                {
                    Bitmap img_hero = new Bitmap("intro/ezgif-frame-" + i.ToString() + ".png");
                    Intro.imgs.Add(img_hero);

                }
            }
        }
        void SetupYOUWIN ()
        {
            youwin.x =  0;
            youwin.y =  0;

            youwin.w = this.Width;
            youwin.h = this.Height;

            for (int i = 0; i <= 28; i++)
            {
                    Bitmap img_hero = new Bitmap("youwin/" + i.ToString() + ".gif");
                    youwin.imgs.Add(img_hero);
            }
        }
        void lizard_setup()
        {
            //lizard.Called = true;

            lizard.actor_walk_frame_shot1 = 5;
            lizard.actor_frame_Dead = 6;
            lizard.actor_Ph_num_frames = 6;
            lizard.actor_walk_frame_Idle = 3;
            lizard.actor_walk_frame = 6;
            lizard.actor_damage_n_frames = 2;

            lizard.x = 200;
            lizard.w = 200;
            lizard.h = 200;
            lizard.y = Ground - lizard.h;

            lizard.actor_hp.x = lizard.x;
            lizard.actor_hp.y = lizard.y - 50;
            lizard.actor_hp.w = 100;
            lizard.actor_hp.h = 50;
            Enemys.Add(lizard);
        }
        void emeny_setup(string path, int[] enemy, int number_enemy)
        {
            for (int m = 0; m < enemy.Length; m++)
            {

                int ind = enemy[m];
                if (ind == 0)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_walk_frame_Idle; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "Idleflop/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();
                        Enemys[number_enemy].fidelimgs.Add(img_hero);
                    }

                }
                if (ind == 1)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_walk_frame_Idle; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "Idle/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].idelimgs.Add(img_hero);
                    }

                }
                if (ind == 2)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_walk_frame_shot1; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "Attack_1/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].shot_1_imgs.Add(img_hero);
                    }
                }
                if (ind == 12)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_walk_frame_shot2; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "Attack_2/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].shot_2_imgs.Add(img_hero);
                    }
                }
                if (ind == 3)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_walk_frame_run; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "run/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].runimgs.Add(img_hero);
                    }
                }
                if (ind == 4)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_frame_Dead; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "Dead/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].Deadimgs.Add(img_hero);
                    }
                }
                if (ind == 5)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_Ph_num_frames; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "ph_bar/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].actor_hp.hps.Add(img_hero);
                    }
                }
                if (ind == 6)
                {
                    for (int j = 0; j < 10; j++)
                    {
                        cimage bullet = new cimage();
                        Enemys[number_enemy].Bullets.Add(bullet);
                        for (int i = 1; i <= Enemys[number_enemy].fire_Bullet; i++)
                        {
                            Bitmap img_hero = new Bitmap(path + "Bull/" + i.ToString() + ".png");
                            img_hero.MakeTransparent();

                            bullet.nbull.Add(img_hero);
                        }
                    }
                }
                if (ind == 7)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_walk_frame; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "walk/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].imgs.Add(img_hero);
                    }
                }
                if (ind == 8)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_damage_n_frames; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "hurt/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].damages.Add(img_hero);
                    }
                }
                if (ind == 9)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_walk_frame; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "walkflop/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].fimgs.Add(img_hero);
                    }
                }

                //

                if (ind == 10)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_damage_n_frames; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "hurtflop/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].fdamages.Add(img_hero);
                    }
                }
                
                if (ind == 11)
                {
                    for (int i = 1; i <= Enemys[number_enemy].actor_walk_frame_shot1; i++)
                    {
                        Bitmap img_hero = new Bitmap(path + "Attack_1flop/" + i.ToString() + ".png");
                        img_hero.MakeTransparent();

                        Enemys[number_enemy].fshot_1_imgs.Add(img_hero);
                    }
                }
                
            }
            number_enemys++;
        }

        void Final_Gate()
        {
            FinalSetup = true;
            for (int i =1; i< 6; i++)
            {
                Bitmap IMG = new Bitmap("gate/" + i.ToString()+".png");
                finalGate.gate_img.Add(IMG);
            }

            finalGate.x = this.Width - finalGate.gate_img[0].Width - 40  ;
            finalGate.y = this.Height - finalGate.gate_img[0].Height  +80;
            finalGate.h = 200;
            finalGate.w = 200;
   
        }
        void Bouns()
        {
            HP_Bonus.img = new Bitmap("Bouns/HP_Bonus.png");
            Damage_Bonus.img = new Bitmap("Bouns/donthurt.png");
            HeartBouns.img = new Bitmap("Bouns/HBouns.png");
            FinalKey.img = new Bitmap("Bouns/key.png");
           
        }
        void setupBoard()
        {
            Bitmap img_Score = new Bitmap("back_ground/Score" + ".png");
            img_Score.MakeTransparent();

            Bitmap img_title = new Bitmap("back_ground/title" + ".png");
            img_title.MakeTransparent();
            ScoreBoard.w = 300;
            ScoreBoard.h = 200;
            ScoreBoard.x = (this.Width - ScoreBoard.w) / 2;
            ScoreBoard.y = 0;
            ScoreBoard.img = img_Score;
            titleScore.w = ScoreBoard.w;
            titleScore.h = 50;
            titleScore.x = ScoreBoard.x + (ScoreBoard.w - titleScore.w) / 2;
            titleScore.y = 0;
            titleScore.img = img_title;
            ScoreBoard.img = img_Score;
            scoreBoardY = ScoreBoard.y + 16;
            scoreBoardX = ScoreBoard.x + 50;
        }
        void setup_Ladder()
        {
            Laddersetuped = true;
            int y = 220;
            for (int i = 0; i <= 4; i++)
            {
                OneLadder l = new OneLadder();
                l.x = -50;
                selam = l.x;
                l.y = y;
                l.w = 200;
                l.h = 150;
                l.img = new Bitmap("Ladders/6.png");
                l.ishere = true;
                if (i == 0)
                {
                    l.img = new Bitmap("Ladders/5.png");
                }
                ladders.Add(l);
                y += l.h - 5;
            }
        }
        void Hell_setup()
        {
            Hell.actor_walk_frame = 6;
            Hell.actor_walk_frame_Idle = 3;
            Hell.actor_walk_frame_shot2 = 4;
            Hell.actor_walk_frame_shot1 = 6;
            Hell.actor_frame_Dead = 2;
            Hell.actor_Ph_num_frames = 6;

            Hell.x = Spaceship.x;
            Hell.y = Ground - 200;

            Hell.actor_hp.x = 0;
            Hell.actor_hp.y = 5;
            Hell.actor_hp.w = 300;
            Hell.actor_hp.h = 50;
            Enemys.Add(Hell);
        }
        void hero_setup()
        {
            hero.actor_walk_frame = 7;
            hero.actor_walk_frame_run = 8;
            hero.actor_walk_frame_Idle = 2;
            hero.actor_walk_frame_shot1 = 9;
            hero.actor_walk_frame_shot2 = 4;
            hero.actor_walk_frame_shot3 = 5;
            hero.actor_Ph_num_frames = 5;
            hero.actor_nclimb_frames = 5;
            hero.fire_Bullet = 5;
            hero.Jump_frames = 8;
            hero.actor_damage_n_frames = 4;
            hero.actor_frame_Dead = 4;
            hero.actor_hp.x = 0;
            hero.actor_hp.y = 5;
            hero.actor_hp.w = 300;
            hero.actor_hp.h = 50;
            hero.singleBullet.single_img = new Bitmap("single.png");
            for (int i = 1; i <= hero.actor_nclimb_frames; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_climb/" + i.ToString() + ".png");
                img_hero.MakeTransparent();
                hero.climbimg.Add(img_hero);
            }
            for (int i = 1; i <= hero.actor_walk_frame_shot3; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_shot3/" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.shot_3_imgs.Add(img_hero);
            }
            for (int i = 1; i <= hero.Jump_frames; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/Jump/" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.Jumpimg.Add(img_hero);

            }
            for (int i = 1; i <= hero.actor_Ph_num_frames; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_ph/ph" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.actor_hp.hps.Add(img_hero);

            }
            for (int i = 1; i <= hero.actor_walk_frame; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_walk/w" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.imgs.Add(img_hero);
            }
            for (int i = 1; i <= hero.actor_walk_frame_run; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_run/run" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.runimgs.Add(img_hero);
            }
            for (int i = 1; i <= hero.actor_walk_frame_Idle; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_idel/Idle" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.idelimgs.Add(img_hero);
            }
            for (int i = 1; i <= hero.actor_frame_Dead; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_Dead/" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.Deadimgs.Add(img_hero);
            }
            for (int i = 1; i <= hero.actor_walk_frame_shot1; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_shot1/Shot_1_" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.shot_1_imgs.Add(img_hero);
            }
            for (int i = 1; i <= hero.actor_walk_frame_shot2; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_shot2/" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.shot_2_imgs.Add(img_hero);
            }
            for (int i = 1; i <= hero.actor_damage_n_frames; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_damage/" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.damages.Add(img_hero);
            }

            for (int j = 0; j < 100; j++)
            {
                cimage bullet = new cimage();
                hero.Bullets.Add(bullet);
                for (int i = 1; i <= hero.fire_Bullet; i++)
                {
                    Bitmap img_hero = new Bitmap(
                        "Hero/hero_Bullet/fire_1_b" + i.ToString() + ".png"
                    );
                    img_hero.MakeTransparent();

                    bullet.nbull.Add(img_hero);
                }
            }
            hero.x = 5;
            hero.y = this.Height - 300;
        }

        void flop_hero()
        {
            for (int i = 1; i <= hero.actor_walk_frame_shot2; i++)
            {
                Bitmap img_hero = new Bitmap("Hero/hero_shot2f/" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.fshot_2_imgs.Add(img_hero);
            }
            for (int i = 1; i <= hero.actor_nclimb_frames; i++)
            {
                Bitmap img_hero = new Bitmap("Hero_flop/hero_climb/" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.fclimbimg.Add(img_hero);
            }

            for (int i = 1; i <= hero.Jump_frames; i++)
            {
                Bitmap img_hero = new Bitmap("Hero_flop/Jump/" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.fJumpimg.Add(img_hero);
            }

            for (int i = 1; i <= hero.actor_Ph_num_frames; i++)
            {
                Bitmap img_hero = new Bitmap("Hero_flop/hero_ph/ph" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.actor_hp.hps.Add(img_hero);
            }

            for (int i = 1; i <= hero.actor_walk_frame; i++)
            {
                Bitmap img_hero = new Bitmap("Hero_flop/hero_walk/w" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.fimgs.Add(img_hero);
            }

            for (int i = 1; i <= hero.actor_walk_frame_run; i++)
            {
                Bitmap img_hero = new Bitmap("Hero_flop/hero_run/run" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.frunimgs.Add(img_hero);
            }

            for (int i = 1; i <= hero.actor_walk_frame_Idle; i++)
            {
                Bitmap img_hero = new Bitmap("Hero_flop/hero_idel/Idle" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.fidelimgs.Add(img_hero);
            }

            for (int i = 1; i <= hero.actor_frame_Dead; i++)
            {
                Bitmap img_hero = new Bitmap("Hero_flop/hero_Dead/" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.fDeadimgs.Add(img_hero);
            }

            for (int i = 1; i <= hero.actor_walk_frame_shot1; i++)
            {
                Bitmap img_hero = new Bitmap("Hero_flop/hero_shot1/Shot_1_" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.fshot_1_imgs.Add(img_hero);
            }
           
            for (int i = 1; i <= hero.actor_walk_frame_shot3; i++)
            {
                Bitmap img_hero = new Bitmap("Hero_flop/hero_shot3f/" + i.ToString() + ".png");
                img_hero.MakeTransparent();

                hero.fshot_3_imgs.Add(img_hero);
            }

            for (int i = 1; i <= hero.actor_damage_n_frames; i++)
            {
                Bitmap img_hero = new Bitmap("Hero_flop/hero_damage/" + i.ToString() + ".png");
                img_hero.MakeTransparent();
                hero.fdamages.Add(img_hero);
            }
        }

        void padssetup()
        {
            
            hero.x = 50;
            padssetuped = true;
            int startX = 250;
            int startXtrap = 250;
            int startYf = 800;
            int startY = 700;
            int space = 250;  

            for (int i = 0; i < 5; i++)
            {
                pads step = new pads();

                step.imgs.Add(new Bitmap("pads/1.png"));
                step.imgs.Add(new Bitmap("pads/2.png"));

                step.x = startX +  (i * space );
                if (i == 0)
                {
                    step.y = startYf;
                }
                else
                {
                    step.y = startY;
                }

                steps.Add(step);
            }
            for (int i = 0; i < 12; i++)
            {
                normal_img trap = new normal_img();
                trap.img = new Bitmap("trap.png");
                trap.y = this.Height - 150;
                trap.w = 100;
                trap.h = 50;
                trap.x = startXtrap + (trap.w * i);
                traps.Add(trap);
            }

        }

        void MovePads()
        {

            if (steps.Count < 5)
                return;
            for (int i = 1; i < steps.Count - 1; i++)
            {
                steps[i].MinY = 400 + i * 20; 
                steps[i].maxY = 750 - i * 20;
                steps[i].maxtimer =  10 * i+1;
            }

            for (int i = 1; i < steps.Count - 1; i++)
            {
                steps[i].y += steps[i].speed;

                if (steps[i].y >= steps[i].maxY)
                {
                    steps[i].y = steps[i].maxY;
                    steps[i].speed *= -1;
                }
                if (steps[i].y <= steps[i].MinY)
                {
                    steps[i].y = steps[i].MinY;
                    steps[i].speed *= -1;
                }

                //steps[i].timerchangeimg++;
                //if (steps[i].timerchangeimg >= steps[i].maxtimer && steps[i].imgs.Count > 0)
                //{
                //    steps[i].nframe = (steps[i].nframe + 1) % steps[i].imgs.Count;
                //    steps[i].timerchangeimg = 0;
                //}
            }

        }
        public class normal_img
        {
            public int x;
            public int y;
            public int w = 50;
            public int h = 50;
            public int frame_gate = 0;
            public bool  create = false  ;
            public int  spaceshipState = 0  ;
            public bool  taket = false  ;
            public Bitmap img;
            public List <Bitmap> gate_img = new List<Bitmap>();
            public List <Bitmap> heartimgs = new List<Bitmap>();
            public int frame_heart = 0;

            public void drawmystep(Graphics g)
            {
                g.DrawImage(img, x, y, w, h);
            }
            public void drawmygate(Graphics g)
            {
                g.DrawImage(gate_img[frame_gate], x, y, w, h);
            }
            public void drawmyheart(Graphics g)
            {
                g.DrawImage(heartimgs[frame_heart], x, y, w, h);
            }
        }
        public class HP
        {
            public int x;
            public int y;
            public int w = 50;
            public int h = 50;
            public List<Bitmap> hps = new List<Bitmap>();
            public int hpnum = 0;
            public void drawph(Graphics g)
            {
                g.DrawImage(hps[hpnum], x, y, w, h);
            }
        }
        public class rec
        {
            public int x;
            public int y;
            public int w = 50;
            public int h = 50;
            public Brush b;
            public void drawrec(Graphics g)
            {
                b = new SolidBrush(Color.White);
                g.FillRectangle(b, x, y, w, h);
            }
        }
        public class AdvImg
        {
            public Rectangle Dest = new Rectangle();
            public Rectangle Src = new Rectangle();
            public Bitmap img;
            public void drawmyimg(Graphics g)
            {
                g.DrawImage(img, Dest, Src, GraphicsUnit.Pixel);
            }
        }
        public class actorimg
        {               
            public int actor_walk_frame = 0,
            actor_walk_frame_run = 0,
            actor_walk_frame_Idle = 0,
            actor_walk_frame_shot1 = 0,
            actor_walk_frame_shot2 = 0,
            actor_walk_frame_shot3 = 0,
            actor_damage_n_frames = 0,
            actor_Ph_num_frames = 0,
            fire_Bullet = 0,
            actor_frame_Dead = 0,
            actor_nclimb_frames = 0,
            distance = 0,
            Jump_frames = 0,
            timer = 0;

            public bool Called = false;
            public int x;
            public int y;
            public int w = 200;
            public int h = 200;

            public List<cimage> Bullets = new List<cimage>();
            public List<cimage> Bullets_valid = new List<cimage>();
            public int num_bullets = 0;

            public cimage singleBullet = new cimage(); 
            public List<Bitmap> imgs = new List<Bitmap>();
            public int indimg = 0;

            public List<Bitmap> fimgs = new List<Bitmap>();
            public int findimg = 0;

            // Damage
            public List<Bitmap> damages = new List<Bitmap>();
            public int ndamage = 0;

            public List<Bitmap> fdamages = new List<Bitmap>();
            public int nfdamage = 0;

            // Jump
            public List<Bitmap> Jumpimg = new List<Bitmap>();
            public int nJump = 0;

            public List<Bitmap> fJumpimg = new List<Bitmap>();
            public int nfJump = 0;

            // Climb
            public List<Bitmap> climbimg = new List<Bitmap>();
            public int nclimb = 0;

            public List<Bitmap> fclimbimg = new List<Bitmap>();
            public int nfclimb = 0;

            // Run
            public List<Bitmap> runimgs = new List<Bitmap>();
            public int run_img = 0;

            public List<Bitmap> frunimgs = new List<Bitmap>();
            public int frun_img = 0;

            // Idle
            public List<Bitmap> idelimgs = new List<Bitmap>();
            public int idel_num = 0;

            public List<Bitmap> fidelimgs = new List<Bitmap>();
            public int fidel_num = 0;

            // Dead
            public List<Bitmap> Deadimgs = new List<Bitmap>();
            public int Dead_num = 0;

            public List<Bitmap> fDeadimgs = new List<Bitmap>();
            public int fDead_num = 0;

            // Shot
            public List<Bitmap> shot_1_imgs = new List<Bitmap>();
            public int shot_1_num = 0;

            public List<Bitmap> fshot_1_imgs = new List<Bitmap>();
            public int fshot_1_num = 0;
            // Shot2
            public List<Bitmap> shot_2_imgs = new List<Bitmap>();
            public int shot_2_num = 0;

            public List<Bitmap> fshot_2_imgs = new List<Bitmap>();
            public int fshot_2_num = 0;
            // Shot3

            public List<Bitmap> shot_3_imgs = new List<Bitmap>();
            public int shot_3_num = 0;

            public List<Bitmap> fshot_3_imgs = new List<Bitmap>();
            public int fshot_3_num = 0;


            public HP actor_hp = new HP();
            public int flagjump = 0;


            public string state = "idle";
            public string direction = "R";

            public bool remove = false;

            public void drawmyactor(Graphics g)
            {
                g.DrawImage(imgs[indimg], x, y, w, h);
            }
            public void drawfmyactor(Graphics g)
            {
                g.DrawImage(fimgs[findimg], x, y, w, h);
            }


            public void drawJump(Graphics g)
            {
                g.DrawImage(Jumpimg[nJump], x, y, w, h);
            }

            public void drawfJump(Graphics g)
            {
                g.DrawImage(fJumpimg[nfJump], x, y, w, h);
            }

            public void drawactordamage(Graphics g)
            {
                g.DrawImage(damages[ndamage], x, y, w, h);
            }

            public void drawactorfdamage(Graphics g)
            {
                g.DrawImage(fdamages[nfdamage], x, y, w, h);
            }

            public void drawactorclimb(Graphics g)
            {
                g.DrawImage(climbimg[nclimb], x, y, w, h);
            }

            public void drawactorfclimb(Graphics g)
            {
                g.DrawImage(fclimbimg[nfclimb], x, y, w, h);
            }
            public void drawrunactor(Graphics g)
            {
                g.DrawImage(runimgs[run_img], x, y, w, h);
            }

            public void drawfrunactor(Graphics g)
            {
                g.DrawImage(frunimgs[frun_img], x, y, w, h);
            }
            public void drawhero_idel(Graphics g)
            {
                g.DrawImage(idelimgs[idel_num], x, y, w, h);
            }

            public void drawhero_fidel(Graphics g)
            {
                g.DrawImage(fidelimgs[fidel_num], x, y, w, h);
            }


            public void drawhero_dead(Graphics g)
            {
                g.DrawImage(Deadimgs[Dead_num], x, y, w, h);
            }

            public void drawhero_fdead(Graphics g)
            {
                g.DrawImage(fDeadimgs[fDead_num], x, y, w, h);
            }

            public void drawhero_shot_1(Graphics g)
            {
                g.DrawImage(shot_1_imgs[shot_1_num], x, y, w, h);
            }

            public void drawhero_fshot_1(Graphics g)
            {
                g.DrawImage(fshot_1_imgs[fshot_1_num], x, y, w, h);
            }
            public void drawhero_shot_2(Graphics g)
            {
                g.DrawImage(shot_2_imgs[shot_2_num], x, y, w, h);
            }

            public void drawhero_fshot_2(Graphics g)
            {
                g.DrawImage(fshot_2_imgs[fshot_2_num], x, y, w, h);
            }
            public void drawhero_shot_3(Graphics g)
            {
                g.DrawImage(shot_3_imgs[shot_3_num], x, y, w, h);
            }

            public void drawhero_fshot_3(Graphics g)
            {
                g.DrawImage(fshot_3_imgs[fshot_3_num], x, y, w, h);
            }

        }
        void setuproc ()
        {
            RocketSetuped = true;
            int locx = 100;
            for (int k = 0; k < 5; k++)
            {
                Missile roc = new Missile();
                roc.x = locx;
                roc.y = 200;

                locx += 500;
                roc.w = 50;
                roc.h = 100;

                for (int i = 1; i < 10; i++)
                {
                    Bitmap img_hero = new Bitmap("level_1_Enemy/roc/roc1/" + "e" + i.ToString() + ".png");
                    roc.Explosion.Add(img_hero);
                }
                for (int i = 1; i < 4; i++)
                {
                    Bitmap img_hero = new Bitmap("level_1_Enemy/roc/roc1/" + "f" + i.ToString() + ".png");
                    roc.fly.Add(img_hero);
                }
                Rockets.Add(roc);
            }
        }
        public class cimage
        {
            public int x;
            public int y;
            public int w;
            public int h;
            public int valid = 0;
            public int dir = 1;
            public Bitmap single_img ;
            public int stateSingle = -1;
            public int state = -1;

            public List<Bitmap> nbull = new List<Bitmap>();
            public int Bullet_num = 0;
            public void drawSingleBullet(Graphics g)
            {
                 g.DrawImage(single_img, x, y, w, h);   
            }
            public void drawBullet(Graphics g)
            {
                if (Bullet_num < nbull.Count)
                {
                    g.DrawImage(nbull[Bullet_num], x, y, w, h);
                }
            }
        }
        public class OneLadder
        {
            public int x, y, w, h;
            public bool ishere = false;

            public Bitmap img;

            public void Draw(Graphics g)
            {
                g.DrawImage(img, x, y, w, h);
            }
        }
        public class elvetor
        {
            public int x, y, w, h;
            public Bitmap img;

            public void Draw(Graphics g)
            {
                g.DrawImage(img, x, y, w, h);
            }
        }
        public class pads
        {
            public int x, y, w = 150 , h = 100;
            public List <Bitmap> imgs = new List<Bitmap>();
            public int nframe = 0;
            public int speed = 5;
            public int maxY = 0;
            public int MinY = 0;
            public int timerchangeimg = 0;
            public int timermove = 0;
            public int maxtimer = 0;
            public void Draw(Graphics g)
            {
                g.DrawImage(imgs[nframe], x, y , w, h);
            }
        }
        public class Laser
        {
            public int x, y, w, h;
            public bool canDraw = false;
            public int dir = 1, timer = 0;
            public List<Bitmap> dircet = new List<Bitmap>();
            public int dircet_num = 0;
            public void Draw(Graphics g)
            {
                g.DrawImage(dircet[dircet_num], x, y, w, h);
            }
        }
        public class OVER
        {
            public int x, y, w, h;
            public bool canDraw = false;
            public List<Bitmap> imgs = new List<Bitmap>();
            public int imgf = 0;
            public void Draw(Graphics g)
            {
                g.DrawImage(imgs[imgf], x, y, w, h);
            }
        }
        public class Missile
        {
            public int x, y, w, h;
            public int dir = 1, timer = 0;
            public List<Bitmap> fly = new List<Bitmap>();
            public List<Bitmap> Explosion = new List<Bitmap>();
            public int fly_num = 0;
            public bool remove = false;
            public bool start = false;
            public int Explosion_num = 0;
            public string state = "f";
            public void Drawfly(Graphics g)
            {
                g.DrawImage(fly[fly_num], x, y, w, h);
            }
            public void DrawExplosion(Graphics g)
            {
                g.DrawImage(Explosion[Explosion_num], x, y, w, h);
            }
        }
    }
}
