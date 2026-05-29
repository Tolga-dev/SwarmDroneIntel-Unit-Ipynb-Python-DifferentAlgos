
* LSwarm:
  * collision avoidance for swarm of uav 
  * optimal path by global coverage strategy
  * orca, optimal reciprocal collision avoidance
  * 

* Problems 
  * coordination for overlapping
  * limited local observation 
  * poor centralized control
  * Formation problem - light show
  * dynamic obstacles avoidance in uncertain environments
  * Slam is heavy
  * shape formations - hearth, circle 
  
* Widely Used Algorithms
  * ORCA - Optimal Reciprocal Collision Avoidance
    * Changing the velocity of the agents
  * GNN - Graph Neural Networks
    * Handling Local Information
  * D2CoPlan
    * Map Encoder : Cnn : 
    * Distributed Feature Aggregation : GNN : Share info among agents
    * Local Action Selector : MLP : chooses motion actions
  * Path 
    * A* -ok
    * D* - not used
    * Theta* -ok
    * Theta* lazy -ok
    * rrt -> shit 
  * Swarm
    * Genetic Algorithm, -not used 
    * Ant Colony, -shit
    * Teachinglearning-based, -not used
    * Particle Swarm Optimizations, - half shit - degistirip biraz kullanabilirim
  * Multi Agent Path
    * Decentralized Planning
      * CL - RRT 
      * Priority to each agent order paths 
      * D* lite multi agents path planner
  * Hungarian Algo
    * Assign cost efficient position, task distribution

* General Claims
  * priority-based planning is suck
    * said, you have to know everything, agent's positions, environment positions
  * ORCA is suck in dense places
  * GNN is limited in complex environments
  * centralized method don't scale with many robots well 
  * Use ORCA(Local Collision) and Rtt to prevent getting stuck in local minima
  * multiple non-cooperating swarms of unmanned aerial vehicles to independently cover a common area

* General Gaps
  * Dynamic Chunk Generation World
  * Mainly used in 2d, not 3d environments
  * ORCA kullanilan yerde genelde RTT kullanilmis diger algolar kullanilmamis
  * Kapali Ortam
  * Bilinen Ortam
  * dinamik olarak degismeyen ortam
  * Senaryo tabanli durumlar
  * multi agent control in large unitd - RTS based 
  * local obstacle avoidance into deadlock
  
* Possible Question
  * How can a decentralized swarm of drones achieve efficient and collision-free 
path planning in 3D dynamic and expandable environments, 
considering limited local observations and the absence of centralized control?

* Possible Solution
  * Local Collision Prevention
    * Use Orca mixed with PSO
  * Path
    * Theta* and A* performance comparison
  * Environment 3D
    * Dynamic Chunk Generation with Tree

* Made
  * Environment Dynamic 3D
  * A* 
 

- My Note 
Simulations are performed to demonstrate
that controlled navigation of robot swarms/clusters is achieved with three subtasks, which are
recruitment, alignment and movement.
follow a trajectory avoiding collisions using local reference coordinates (Mastellone et al., 2008).

* https://ris.utwente.nl/ws/portalfiles/portal/250821359/Botteghi_2020_Multi_agent_path_planning_of_roboti.pdf
* https://pdf.sciencedirectassets.com/271506/1-s2.0-S0957417422X00079/1-s2.0-S0957417422003220/main.pdf?X-Amz-Security-Token=IQoJb3JpZ2luX2VjECMaCXVzLWVhc3QtMSJGMEQCIFQak6pm%2B7DGn7nnSNzwdZi52iIKfV43P6JfL6HTF0jTAiBebltZ5reXxYKVtDFOsXmvhOADIkzrZUl%2B2RSgzeroTiq7BQi7%2F%2F%2F%2F%2F%2F%2F%2F%2F%2F8BEAUaDDA1OTAwMzU0Njg2NSIMxoMLH7VuA7btNDk6Ko8FJgHxphF7%2BF28gDFvjOdQraKk032tQaLK%2FPdYjOazMoABa%2FdkU6w90Ccvrjphk%2B3fzSzd9ui1jzYfgkaaGLWlHmEegYix96bpKwTpi3WZGaYRoiWBlqM3zba%2FzvC%2BsoUPLyfJxVviYJv9LVBe8vIe%2FhHRTPHswkhgf%2BT4hi9PLqywookkNHEhwz7jtS0UXhYrcd%2FGLF6SFS1SLKZOGaJ%2Bg8hL%2FZbyRa48WILfl09J8MlUTKAcTGyzKSXn0v8SVV9zAUXgJ74hul4etutIEZ0H8ru3hUDedvUS4UUCSPhj2eQRG0g7Fxxdcvq1vsV9AJWcKEh6pPY%2B0cnel0oj1k9tInGoB4AIFJYvqR2C7WK3ei6%2BTQrekhUlaU5Ji9k0lEqewMy5m%2BkDPnM6YRD3eCEPABXs%2FoMvaaTi9Go968aJ0JYbgCyNV6kIICSQ%2Fsohz4BxsjL%2FclPHCvOmAwT%2FJ8VIG7aM%2BAK5I4UYyt%2FOIDSNjViC%2BXjFG%2B4bXT1d2bG6VYYIKtkZklzjLupJ1qeEXLJHd9j1mVT1IlRPm1d4zEErerUPd7ab02EhNDiTT7%2Fc13Ja6Z%2BKEYbjcmFUY2iD%2Fhskg4bfAMhgHAu8FxgqsvfUfEY86KphEn0uEYXdsr3eUsjCrUAzW%2F2pPhCBnhVMqmc3q9LXVKWZVrQ%2FHAiA3MZ%2B1LKRRzDlo6MemQ9bRkL%2FRyfsOtdRKq9dAsk7FzpyKPkXs4zxn2EX8B36wK3kIc%2FwQGzd%2Fl6DZUq8OUDyrcYqQ75FcOysSJmg%2Fb5D9eUvoOi5KjOBT0dftdpEQ7%2BjAsUQ5Ce0X7dJgb3id2g%2Bn5Kp4M31ziEhdCniFj9vT2QAlO5FndZthPc0sKv03taaJ%2FlAsTD6j83ABjqyARth5IusddpXDVsRSPkNrIP1VtX9nN7UkE07dOFcKiSBXNtNVUbyaar8aQFu%2Fu5OoDWZFfKI2ZY7jkR1ESV43mCCWHJvE2QWjCQKj8FRn7gRM%2FvPGAKAhVILnIpYlX3DNDuGesmCPig2tkaD%2BvfJCFd3QlcUb5p4Hq7yyfNw4IJcqh41GpU9Ic7h9ZS7kHrLu8%2BLM6h5q9Jy2McQCizgBVGUOnvdPYFmdDSlEUlTY7ScfYQ%3D&X-Amz-Algorithm=AWS4-HMAC-SHA256&X-Amz-Date=20250501T104115Z&X-Amz-SignedHeaders=host&X-Amz-Expires=300&X-Amz-Credential=ASIAQ3PHCVTYSMTX2KTM%2F20250501%2Fus-east-1%2Fs3%2Faws4_request&X-Amz-Signature=8c73d38a5a2a8f89d8d6d8376d438012fecf06582071c3451653bdbfc268ad85&hash=69476b79c417449e4e022351aa5ccbf6e26cbcc0cd18ddb9f273bd8a846231d6&host=68042c943591013ac2b2430a89b270f6af2c76d8dfd086a07176afe7c76c2c61&pii=S0957417422003220&tid=spdf-1d8bc1f7-9d48-47f2-b1dd-88a41e474a6c&sid=6cf102a7229cf044c438ee25c5ef2381d066gxrqa&type=client&tsoh=d3d3LnNjaWVuY2VkaXJlY3QuY29t&rh=d3d3LnNjaWVuY2VkaXJlY3QuY29t&ua=0e1c5e5d5e0105075456&rr=938eaa575f44d505&cc=tr
* file:///home/xamblot/Desktop/1-s2.0-S0921889022000161-main.pdf
* file:///home/xamblot/Desktop/no.ntnu_inspera_124179917_21874362.pdf -> use this in thesis, 
* https://ieeexplore.ieee.org/stamp/stamp.jsp?tp=&arnumber=10579793
* file:///home/xamblot/Desktop/no.ntnu_inspera_124179917_21874362.pdf
* file:///home/xamblot/Desktop/s00371-022-02696-8.pdf - unity li bu
  * https://pdf.sciencedirectassets.com/777745/1-s2.0-S2666720722X00040/1-s2.0-S2666720722000467/main.pdf?X-Amz-Security-Token=IQoJb3JpZ2luX2VjEDsaCXVzLWVhc3QtMSJHMEUCIQC%2BhoFQ15ykthZY%2Bkyp2m0b1zqRbzlF85Y8NlQImUNddgIgPx64Uu8HxJRqigEBOQaHp3AtFYdc2lneoVfUE8%2BRv6gqvAUI0%2F%2F%2F%2F%2F%2F%2F%2F%2F%2F%2FARAFGgwwNTkwMDM1NDY4NjUiDC5028%2B7TAGBCCFWwSqQBaYKBumrxfwamG2%2FG2NU5KRYEVk0zifrAiAPJ4XINF9UmtE7fTq8ryUeW0319CrxacEsiZABy3ycvE5q%2BPXCeLabmsHQsKiJ%2Bf1DwKHivJlYoaJAei8CYIgoMNx%2Fsev15eYzJFu427s7%2BdTvaFzvBq15KpwBWKz4gW5Jm%2BYAfSonwQB2aoRuDvHF60VhryFSIk3NKSdFDfj8nRiBxXGZNOz0Ch1BZKH31bZ6ytpzV3b%2FRod9YZDa56WmiydDuvn7Crz87fEiqO5mBsWHXntFjiWKeVbuNR6eiVyZ%2FpThH%2FoQDQ13oDufnVj6XOBHn0UmFPky6nb2R06w1aYvBv9ye8NDL1TtFB2TumAOrCr2LNVeTn3zl4zVGIVsOtk0bDRAYXEGVvss%2BL8uFxnMRfooxjVeno2r5AO8i%2B8NEbqcKqPKwX43e094tkTFMKCjMIILY8FehddCZ0do1IeTWR%2BiFVwhb0I60ZiJ3b4c9Eqku0zKPu736Ade6092jS7r0FpxGX1UUYSe9rOXQmurDNJnZdv7Gmxqgw90c13KAZD4YQkElq356%2BPre2gY%2B7OYC7%2FxHr8CIJf5JSCVdTNMQhOCjiT0IA%2FsDWgC4FuhptEt0%2FVwzdW9GJa%2FeYv7RGvZi5V0%2FDSWawsK4b2%2FZzaBHis9mw3H3QctVsnhWgyNOMof8SwHtm92tV%2BPC2bhFKoW3aFX1aHY9V1DeQVuHXvoxS4z4LBn4hCNa39EMPkV07cN3Amiz%2FweGZjg0u0CYSOc5DAVM4r2imDbQ%2FXbQN0zLHlwUXMXiLnUQqJWlTkNsP1tyHBZQd1moOymKpptu7%2BRENAcJD%2B79qzhzTt1Zd4tGg4hIBG34szyXVA9n38DnD2Y6CcWMN%2Bx0sAGOrEBQkk3ld%2BWWsDZ975cUhJp1Fv9aACBveLK4wiDavvaQaTctgt5%2F6FrJcJykQtXZUGFqxGgrRDH%2FsPORE7On3UZ3LBG2ImjbwJArVRMdukVPOjpcj%2B7tHYN%2FtNGlwQKOvcZwduUYEywV%2Fo1RFs1x88FMqLR07HVQclufrLrd37iGRSGn1SZIU7zWkWxGncoDOjMs8yRo61uYEzRg0PpdPdntD%2F63f4kHZe1%2FN0Vr17t08jz&X-Amz-Algorithm=AWS4-HMAC-SHA256&X-Amz-Date=20250502T112608Z&X-Amz-SignedHeaders=host&X-Amz-Expires=300&X-Amz-Credential=ASIAQ3PHCVTYS2DPSUMC%2F20250502%2Fus-east-1%2Fs3%2Faws4_request&X-Amz-Signature=f5e433fe1e9386837410ad19b1a4c07fb98547e21bfcf62e99852e0105a152d1&hash=6417bbe3437bed7559ae77e8618812820b3313f49fb8a30d67a8ed6b636032ce&host=68042c943591013ac2b2430a89b270f6af2c76d8dfd086a07176afe7c76c2c61&pii=S2666720722000467&tid=spdf-1caa2ef6-9e91-4e20-96b1-99de7ffb0432&sid=6cf102a7229cf044c438ee25c5ef2381d066gxrqa&type=client&tsoh=d3d3LnNjaWVuY2VkaXJlY3QuY29t&rh=d3d3LnNjaWVuY2VkaXJlY3QuY29t&ua=0e1c5e5d5f53565f5655&rr=93972974cbbf1eea&cc=tr
* file:///home/xamblot/Downloads/1-s2.0-S0952197623016858-main.pdf


* Generative Diffusion (MADiff/Diffusion-MAPF) ile Velocity-Obstacle tabanlı LSwarm algoritmalarının 3B drone sürülerinde karşılaştırılması”

* Madiff
  * offline reinforcement learning aims to learn policies from pre existing dataset
  * no further interactions
  * making it challenging task
  * q learning
    * fails with extrapolation errors in offline settings
  * supervised are constrainedby model expressiveness
  * Diffusion model
    * it is first diffusion based multi agent learning framework 
    * decentralized and centralized
  * during decentralized
    * it performs teammate modeling 
  * offline rl learns from static datasets without online interactions
    * enabling effective usage of precollected data
  * appliying temporal difference learning
    * causes extrapolation errors
  * single one has more studies than multi 
    * because more challenging
  * centralized - training decentralized execution diffusion model ctde 
  * MADIFF attention-based DM to learn a return-conditional trajectory generation model on a reward-labeled multi-agent interaction dataset.
  * contributions
    * first diffusion based multi agent learning frameworks
      * unifies decentralized policy
      * centralized controller
      * teammate modelling
      * and trajectory prediction
  * preliminaries
    * multi agent offline reinforcement learning
      * partially observable fully cooperative mal problem
    * diffusion models
      * powerful class of generative models, implement data generation process as reversing a forward noising process 
    * diffusing decising making
  * methodology
    * problem of MAL as conditional generative modeling
    * multi agent diffusion with attention
      * agents must learn to coordinate 
        * to solve it, agents, interchange information 
    * centralized training objectives
    * centralized control or decentralized execution
      * centralized control
        * direct and straightforward way
        * online decision tasks 
  * Related Work
    * multi agent offline rl
      * offline rl has become an active topic
      * q learnings have naturally extrapolation error problem
      * MADIFF avoids  extrapolation error, collaborative information while allowing CTDE in a completely offline training manner.
    * Diffision models for decision making 
    * Opening Model
  * Experiments
    * taks descriptions
      * used multiple commonly used multi agent testbeds
        * multi agent particle environments mpe
          * three predators try to catch a pre trained prey opponent
  * Numerical Results
    * offline marl
      * madiff d best result 
    * if there is a problem it is because local optima in multi agents
    * matp on the nba dataset
    * Qualitative analysis on teammate modeling
  * Limitations
    * scalability to many agents
      * madiff-d requires each to infer all teammater's future trajectories 
        * difficult, not important in envs with large number of agents
      * 8 agent - smac - not suitable madiff-d with tens or hundreds of agents
    * applicability in highly stochastic environments
      * in high stochastic environments, the model may not be able to learn a good policy
      * since, sequence modelling algos, are susceptible to high reqard offline trajectories 
      * since madiff is sequence model, it shares this weakness
  * conclusion
    * madiff
      * a new generative multi agent learning framework
      * fırst dıffusıon based offlıne multı agent learnıng algo
      * behaves as both dent and cent 
      * teammate modelıng
      * strong performance
  * outline
    * 

* LSwarm: Efficient Collision Avoidance for Large Swarms With Coverage Constraints in Complex Urban Scenes
  * learn how does a orca algorithm work
    * and check kalman  
  * PQP check


* Sources
  * https://user.eng.umd.edu/~mumu/files/asp_RAL2019.pdf
  * https://proceedings.neurips.cc/paper_files/paper/2024/file/07e278a120830b10aae20cc600a8c07b-Paper-Conference.pdf


* zaten makalelerde, benchmarklari yapilmis, ikisini tekrar implement edip, denemek mantikli mi
* ayni senaryo olarak gidilip cozum uretilebilinir diye dusunuyorum
  
* genel iki rapor birbirinden farkli problemler cozuyor,
  * madiff
    * offline ogrenirken, bunu rl ile kendisine yeni ornek yapmak
  * lswarm
    * gercek zamanli o an hesaplayarak gidiyorlar
elma ile armut karsilastirmasi olmaktan cikarmak icin, ayni problem senaryosu yazilacak.  

* Sim
  * 3d grid based
  * 10 drone
    * mapdiff 10 ve ustu ile iyi calismiyormus yazar oyle diyor
  * Gorev
    * en kisa surede
    * her drone kendi bolgesinde
    * carpisma yasanmadan ilerleme
    * toplan katedilen yol
    * gorev basari orani
    * trajectory duzgunlugu
    * hesaplama 

* genel yapilabilir analizler
  * carpismama durumlari icin hangisi kullanilabilir
  * hangisi daha verimli, sure yol
  * engel ve dinamik yapili ortamlarda hangisi daha iyi
  * hangi yontem daha uygulanabilir



