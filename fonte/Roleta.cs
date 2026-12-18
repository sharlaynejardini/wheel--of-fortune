using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Markup;
using System.Security.Cryptography;
using System.Windows.Shapes;
using System.Windows.Threading;
class Roleta : Window {
 const string layout=@"<Viewbox xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
 <Grid Name='page' Width='1140' Height='760'>
 <Grid.Resources>
 <Style TargetType='Button'><Setter Property='FontSize' Value='20'/><Setter Property='FontWeight' Value='Bold'/><Setter Property='Foreground' Value='#35115f'/><Setter Property='Background' Value='#ffe052'/><Setter Property='Padding' Value='20,10'/><Setter Property='Cursor' Value='Hand'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'><Border Background='{TemplateBinding Background}' Padding='{TemplateBinding Padding}' CornerRadius='22'><ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border></ControlTemplate></Setter.Value></Setter>
 <Style.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter Property='Opacity' Value='.83'/></Trigger><Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='.6'/></Trigger></Style.Triggers></Style>
 </Grid.Resources>
 <Grid Margin='24,14,24,20'>
 <Grid.RowDefinitions><RowDefinition Height='90'/><RowDefinition/></Grid.RowDefinitions>
 <DockPanel Margin='0,0,0,12'>
 <Button Name='sound' DockPanel.Dock='Right' VerticalAlignment='Center' Margin='14,0,0,0' Background='#decbff'>Som ligado</Button>
 <Viewbox HorizontalAlignment='Left' StretchDirection='DownOnly'><StackPanel>
 <TextBlock FontSize='44' FontStyle='Italic' FontWeight='Black'>Confraternização <Run Foreground='#ffdf45'>2027</Run></TextBlock>
 <TextBlock Foreground='#dcc4ff' FontSize='18' FontWeight='Bold'>EMEF DEP. AGENOR LINO DE MATTOS</TextBlock>
 </StackPanel></Viewbox></DockPanel>
 <Grid Grid.Row='1' Name='area'>
 <Grid.RowDefinitions><RowDefinition/><RowDefinition Height='0'/></Grid.RowDefinitions>
 <Grid.ColumnDefinitions><ColumnDefinition Width='380'/><ColumnDefinition/></Grid.ColumnDefinitions>
 <Border Name='card' Padding='18' CornerRadius='26' Background='#38216a' BorderBrush='#865ec4' BorderThickness='1'>
 <DockPanel Name='panel'>
 <Button DockPanel.Dock='Bottom' Name='clear' Margin='0,12,0,0' Background='#ddc7ff'>Limpar lista</Button>
 <StackPanel DockPanel.Dock='Top'>
 <DockPanel><TextBlock FontSize='21' FontWeight='Bold'>NOMES</TextBlock><TextBlock Name='count' TextAlignment='Right' FontSize='21' FontWeight='Bold'/></DockPanel>
 <TextBlock Margin='0,8,0,14' FontSize='16' Foreground='#e5d7ff'>Digite ou cole um nome por linha.</TextBlock>
 </StackPanel>
 <TextBox Name='list' MaxLength='0' Background='#231347' Foreground='White' CaretBrush='White' BorderThickness='0' Padding='10' FontSize='21' AcceptsReturn='True' VerticalScrollBarVisibility='Auto' HorizontalScrollBarVisibility='Auto'/>
 </DockPanel></Border>
 <DockPanel Name='stage' Grid.Column='1'>
 <Button Name='spin' DockPanel.Dock='Bottom' HorizontalAlignment='Center' Width='290' Height='62' Margin='0,14,0,0' FontSize='26'>SORTEAR</Button>
 <Viewbox><Canvas Width='528' Height='555'>
 <Canvas Name='wheel' Canvas.Top='27' Width='528' Height='528' RenderTransformOrigin='0.5,0.5'/>
 <Canvas Canvas.Left='-509' Canvas.Top='-99'>
 <Path Data='M 750,136 A 23,23 0 1 1 796,136 L 773,175 Z' Fill='#ff3260' Stroke='White' StrokeThickness='4'/>
 <Ellipse Canvas.Left='765' Canvas.Top='120' Width='16' Height='16' Fill='White'/>
 </Canvas></Canvas></Viewbox></DockPanel>
 </Grid></Grid>
 <Grid Name='result' Visibility='Collapsed'><Grid.Background><RadialGradientBrush><GradientStop Color='#8520ba'/><GradientStop Color='#1b1045' Offset='1'/></RadialGradientBrush></Grid.Background>
 <Viewbox Stretch='Fill'><Canvas Width='1140' Height='760' Name='party' ClipToBounds='True'/></Viewbox>
 <StackPanel VerticalAlignment='Center'>
 <TextBlock FontSize='44' FontWeight='Bold' HorizontalAlignment='Center'>✦  NOME SORTEADO  ✦</TextBlock>
 <Viewbox Height='240' Margin='40,30' RenderTransformOrigin='.5,.5' Name='zoom'><TextBlock Name='winner' FontSize='120' Foreground='#ffe342' FontWeight='Black'/></Viewbox>
 <StackPanel Orientation='Horizontal' HorizontalAlignment='Center'><Button Name='back'>Continuar</Button><Button Margin='20,0,0,0' Name='remove' Background='#dcc7ff'>Retirar da roleta</Button></StackPanel>
 </StackPanel></Grid></Grid></Viewbox>";
 Viewbox root;
 T Get<T>(string name) where T:FrameworkElement { return (T)root.FindName(name); }
 Button Btn(string name){return Get<Button>(name);}
 TextBox list;
 Canvas wheel;
 string[] names;
 int chosen;
 readonly List<string> drawn=new List<string>();
 static string Key(string name){return Regex.Replace(name.Trim().Normalize(),@"\s+"," ").ToUpperInvariant();}
 int[] Candidates(){
 return Enumerable.Range(0,names.Length).Where(i=>!drawn.Contains(Key(names[i]))).ToArray();
 }
 void Status(){
 int left=Candidates().Length;
 Get<TextBlock>("count").Text=left+" / "+names.Length;
 Btn("spin").Content=left==0&&names.Length>1?"NOVA RODADA":"SORTEAR";
 Btn("spin").IsEnabled=!busy&&names.Length>=2;
 }
 void Pick(){
 int[] pool=Candidates();
 if(pool.Length==0){
 string last=drawn.Last();
 pool=Enumerable.Range(0,names.Length).Where(i=>Key(names[i])!=last).ToArray();
 }
 byte[] b=new byte[4];uint value;
 using(var rng=RandomNumberGenerator.Create()){
 do{rng.GetBytes(b);value=BitConverter.ToUInt32(b,0);}while(value>=4294967296L-4294967296L%pool.Length);
 }
 chosen=pool[value%pool.Length];
 }
 void Record(){
 if(Candidates().Length==0)drawn.Clear();
 drawn.Add(Key(names[chosen]));
 }
 bool muted,busy,loading=true;
 double angle;
 string folder=AppDomain.CurrentDomain.BaseDirectory;
 string file;
 MediaPlayer player=new MediaPlayer();
 RotateTransform turn=new RotateTransform();
 static SolidColorBrush ColorOf(string s){return new SolidColorBrush((Color)ColorConverter.ConvertFromString(s));}
 string[] palette={"#ff287d","#8e49ff","#268aff","#06bdac","#ff9b14","#ff503f","#cd36dd","#455afa"};
 static Point Pos(double r,double a){return new Point(264+r*Math.Sin(a),264-r*Math.Cos(a));}
 void Add(UIElement e,double x,double y){Canvas.SetLeft(e,x);Canvas.SetTop(e,y);wheel.Children.Add(e);}
 void Disk(double r,string color,Point pt){Add(new Ellipse{Width=r*2,Height=r*2,Fill=ColorOf(color)},pt.X-r,pt.Y-r);}
 void Draw(){
 names=list.Text.Split(new char[]{'\r','\n',';',','},StringSplitOptions.RemoveEmptyEntries).Select(s=>s.Trim()).Where(s=>s.Length>0).ToArray();
 if(!loading)try{File.WriteAllText(file,list.Text);}catch(IOException){}catch(UnauthorizedAccessException){}
 names=names.GroupBy(Key).Select(group=>group.First()).ToArray();
 Btn("clear").Content=loading&&names.Length==0&&File.Exists(file)?"Carregar lista anterior":"Limpar lista";
 Status();
 wheel.Children.Clear();turn.BeginAnimation(RotateTransform.AngleProperty,null);turn.Angle=angle=0;
 Point center=Pos(0,0);
 Disk(264,"#ffcf26",center);Disk(257,"#42146a",center);
 for(int i=0;i<48;i++)Disk(5,"#fff6bd",Pos(245,i*Math.PI/24));
 int n=names.Length<2?8:names.Length;
 double step=2*Math.PI/n;
 for(int i=0;i<n;i++){
 var f=new PathFigure{StartPoint=center,IsClosed=true};
 f.Segments.Add(new LineSegment(Pos(233,(i-.5)*step),true));
 f.Segments.Add(new ArcSegment(Pos(233,(i+.5)*step),new Size(233,233),0,false,SweepDirection.Clockwise,true));
 var geo=new PathGeometry();geo.Figures.Add(f);
 Add(new System.Windows.Shapes.Path{Data=geo,Fill=ColorOf(palette[i%8]),Stroke=Brushes.White,StrokeThickness=1},0,0);
 }
 for(int i=0;i<names.Length;i++){
 Point p=Pos(145,i*step);
 var t=new TextBlock{Text=names[i],TextAlignment=TextAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis,Width=160,Height=42,FontWeight=FontWeights.Bold,FontSize=Math.Min(26,Math.Min(510.0/n,Math.Max(13,250.0/names[i].Length))),Foreground=Brushes.White};
 t.Height=t.FontSize*1.45;t.RenderTransformOrigin=new Point(.5,.5);t.RenderTransform=new RotateTransform(i*360.0/n-90+(i>n/2?180:0));Add(t,p.X-80,p.Y-t.Height/2);
 }
 Disk(54,"#ffdd53",center);Disk(48,"#532392",center);
 Add(new TextBlock{Text="★",Width=96,TextAlignment=TextAlignment.Center,FontSize=56,Foreground=Brushes.Gold},216,222);
 }
 void Spin(){
 if(busy||names.Length<2)return;
 busy=true;Get<DockPanel>("panel").IsEnabled=Btn("spin").IsEnabled=false;
 Pick();
 if(!muted){player.Position=TimeSpan.Zero;player.Play();}
 double end=angle+3960+(720-360.0*chosen/names.Length-angle)%360;
 var anim=new DoubleAnimation(angle,end,TimeSpan.FromSeconds(10.6)){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut}};
 anim.Completed+=delegate{angle=end%360;ShowResult();};
 turn.BeginAnimation(RotateTransform.AngleProperty,anim);
 }
 void ShowResult(){
 Record();
 Get<Grid>("result").Visibility=Visibility.Visible;Get<TextBlock>("winner").Text=names[chosen];
 var scale=new ScaleTransform();Get<Viewbox>("zoom").RenderTransform=scale;
 var pop=new DoubleAnimation(.1,1,TimeSpan.FromSeconds(.85)){EasingFunction=new BackEase{EasingMode=EasingMode.EaseOut}};
 scale.BeginAnimation(ScaleTransform.ScaleXProperty,pop);scale.BeginAnimation(ScaleTransform.ScaleYProperty,pop);
 var party=Get<Canvas>("party");party.Children.Clear();Random r=new Random();
 for(int i=0;i<150;i++){
 var piece=new Rectangle{Width=10,Height=18,Fill=ColorOf(palette[i%8]),RenderTransform=new RotateTransform(r.Next(180))};
 party.Children.Add(piece);Canvas.SetLeft(piece,r.Next(1140));Canvas.SetTop(piece,-30);
 piece.BeginAnimation(Canvas.TopProperty,new DoubleAnimation(-30,800,TimeSpan.FromSeconds(2+r.NextDouble()*3)){BeginTime=TimeSpan.FromSeconds(r.NextDouble()*2),RepeatBehavior=new RepeatBehavior(2)});
 }
 }
 void Back(bool remove){
 Get<Grid>("result").Visibility=Visibility.Collapsed;
 busy=false;Get<DockPanel>("panel").IsEnabled=Btn("spin").IsEnabled=true;
 if(remove)list.Text=string.Join(Environment.NewLine,names.Where((s,i)=>i!=chosen));
 Status();
 }
 void Fit(double width,double height){
 if(width<1||height<1)return;
 bool vertical=width<height*1.08;
 double scale=vertical?Math.Min(width/590,height/980):Math.Min(width/890,height/600);
 var page=Get<Grid>("page");
 page.Width=width/scale;page.Height=height/scale;
 var area=Get<Grid>("area");
 area.ColumnDefinitions[0].Width=new GridLength(vertical?0:Math.Min(540,page.Width*.37));
 area.RowDefinitions[1].Height=new GridLength(vertical?Math.Min(430,page.Height*.34):0);
 var card=Get<Border>("card");
 Grid.SetColumn(card,vertical?1:0);Grid.SetRow(card,vertical?1:0);
 Get<DockPanel>("stage").Margin=vertical?new Thickness(0,0,0,18):new Thickness(22,0,0,0);
 }
 Roleta(){
 Title="Confraternização 2027";Width=1140;Height=800;WindowState=WindowState.Maximized;
 Foreground=Brushes.White;Background=new RadialGradientBrush(ColorOf("#562192").Color,ColorOf("#180e41").Color);
 root=(Viewbox)XamlReader.Parse(layout);var host=new Grid();host.Children.Add(root);Content=host;
 host.SizeChanged+=(sender,e)=>Fit(e.NewSize.Width,e.NewSize.Height);
 wheel=Get<Canvas>("wheel");wheel.RenderTransform=turn;
 file=System.IO.Path.Combine(folder,"Professores.txt");
 list=Get<TextBox>("list");list.Text=string.Empty;
 Draw();loading=false;list.TextChanged+=delegate{Draw();};
 player.Open(new Uri(System.IO.Path.Combine(folder,"música","pião-do-baú-em-3d.mp3")));
 Btn("clear").Click+=delegate{
 if(names.Length==0&&File.Exists(file)){
 try{list.Text=File.ReadAllText(file);}catch(Exception e){MessageBox.Show(e.Message);}
 return;
 }
 if(MessageBox.Show("Limpar os nomes e reiniciar a rodada?","NOMES",MessageBoxButton.YesNo)==MessageBoxResult.Yes){drawn.Clear();list.Clear();}
 };
 Btn("spin").Click+=delegate{Spin();};Btn("back").Click+=delegate{Back(false);};Btn("remove").Click+=delegate{Back(true);};
 Btn("sound").Click+=delegate{muted=!muted;player.IsMuted=muted;Btn("sound").Content=muted?"Sem som":"Som ligado";};
 }
 [STAThread] public static int Main(string[] args){
 var app=new Application();var w=new Roleta();
 if(args.Length>0&&args[0]=="--teste"){
 w.loading=true;w.drawn.Clear();
 if(w.names.Length!=0||w.Btn("spin").IsEnabled)return 7;
 w.list.Text=string.Join(Environment.NewLine,Enumerable.Range(1,1000).Select(i=>"Professor "+i));
 if(w.names.Length!=1000||w.list.MaxLength!=0)return 8;
 w.list.Text="Ana\r\nBruno\r\nAlice\r\n  ANA ";
 foreach(var size in new[]{new Size(320,568),new Size(390,844),new Size(768,1024),new Size(568,320),new Size(800,600),new Size(1024,1024),new Size(1366,768),new Size(1920,1080),new Size(2560,1080)}){
 w.Fit(size.Width,size.Height);
 var host=(Grid)w.Content;
 host.Measure(size);host.Arrange(new Rect(size));host.UpdateLayout();
 foreach(var element in new FrameworkElement[]{w.list,w.Btn("spin"),w.Btn("clear"),w.Btn("sound"),w.wheel}){
 var bounds=element.TransformToAncestor(host).TransformBounds(new Rect(element.RenderSize));
 if(bounds.Left<-.1||bounds.Top<-.1||bounds.Right>size.Width+.1||bounds.Bottom>size.Height+.1||bounds.Height<12||bounds.Width<35)return 3;
 }
 if(w.list.ActualHeight<60)return 4;
 }
 if(w.names.Length!=3||w.wheel.Children.Count<56)return 1;
 int last=-1;
 for(int round=0;round<100;round++){
 var seen=new HashSet<int>();
 for(int i=0;i<3;i++){
 w.Pick();
 if(w.chosen==last||!seen.Add(w.chosen))return 5;
 last=w.chosen;w.Record();
 if(w.Candidates().Length!=2-i)return 6;
 }
 }
 w.muted=true;w.Spin();w.ShowResult();w.Back(true);return w.names.Length==2?0:2;
 }
 return app.Run(w);
 }
}

