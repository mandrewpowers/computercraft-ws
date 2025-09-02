local completion = require('cc.completion')
local expect = require('cc.expect')
local strings = require('cc.strings')

-- Libraries
if not rednet.isOpen() then peripheral.find('modem', rednet.open) end
if rednet.isOpen() then
  function rprint(...) local parts = {} for _, v in ipairs({ ... }) do table.insert(parts, tostring(v)) end rednet.broadcast(table.concat(parts, ' '), 'rprint') end
  function rprintf(format, ...) rednet.broadcast(string.format(format, ...), 'rprint') end
end

local parseArgs = (function()local function a(b,c,d)d=d or error;local e,f={},{}local g={}if c.opts then for h,i in pairs(c.opts)do if not i._init_ then i._init_=true;i._fulfilled_=false;i.dest=i.dest or h;g[h]=i;if i.short then g[i.short]=i end;if i.choices then local j=type(i.choices)if j=='table'then local k={}for l,m in ipairs(i.choices)do k[m]=true end;i.choice_map=k elseif j=='function'then i.choice_func=i.choices end end;if i.default then if type(i.default)=='function'then e[i.dest]=i.default()else e[i.dest]=i.default end elseif i.required==nil then i.required=false end end end end;if c.pos then local n,o=false,false;for p,i in ipairs(c.pos)do i._fulfilled_=false;i.index=p;if i.choices then local j=type(i.choices)if j=='table'then local k={}for l,m in ipairs(i.choices)do k[m]=true end;i.choice_map=k elseif j=='function'then i.choice_func=i.choices end end;if i.nargs==-1 then n=true elseif n then error(string.format('Invalid positional argument spec at index %d',p))end;if i.required==nil then i.required=true elseif i.required==false then o=true elseif o then error(string.format('Invalid positional argument spec at index %d',p))end end end;local q,r;while#b>0 do q=r and q or table.remove(b,1)r=false;local s=q:match('^%-%-?(%a[%w%-]*)')if s then local t=g[s:lower():gsub('%-','_')]if not t then d(string.format('Unknown option: %s',q))end;local u=e[t.dest]local v;if not t.nargs or t.nargs==0 then v=true else if#b<t.nargs then d(string.format('Missing value(s) for option: %s',q))end;if t.nargs==1 then local w=table.remove(b,1)if t.choice_map and not t.choice_map[w]or t.choice_func and not t.choice_func(w)then d(string.format('Invalid value(s) for option: %s',q))end;if t.type then v=t.type(w,u)else v=w end else local x={}for p=1,t.nargs do table.insert(x,table.remove(b,1))end;table.insert(x,u)if t.choice_func and not t.choice_func(x)then d(string.format('Invalid value(s) for option: %s',q))end;if t.type then v=t.type(x,u)else v=x end end end;e[t.dest]=v;t._fulfilled_=true else local y=c.pos[#f+1]if not y then d(string.format('Unexpected token: %s',q))end;local z;if not y.nargs or y.nargs==0 or y.nargs==1 then z=1 else z=y.nargs end;if z==1 then if y.choice_map and not y.choice_map[q]or y.choice_func and not y.choice_func(q)then d(string.format('Invalid value(s) for argument: %s',q))end;local v=y.type and y.type(q)or q;table.insert(f,v)if y.dest then f[y.dest]=v end else if z~=-1 and#b<z-1 then d(string.format('Missing value(s) for argument: %d',y.index))end;if z==-1 or z>1 then local A={q}local B=z==-1 and#b or z-1;for p=1,B do table.insert(A,table.remove(b,1))end;if y.choice_func and not y.choice_func(A)then d(string.format('Invalid value(s) for argument: %d',y.index))end;local v=y.type and y.type(A)or A;table.insert(f,v)if y.dest then f[y.dest]=v end end end;y._fulfilled_=true end end;if c.opts then for h,i in pairs(c.opts)do if i.required and not i._fulfilled_ and not i.default then d(string.format('Required option missing: %s',h))end end end;if c.args then for p,i in ipairs(c.pos)do if i.required and not i._fulfilled_ then d(string.format('Required positional missing: %d',p))end end end;return e,f end;local function C(type)return function(D,u)u=u or{}local v=type and type(D,u)or D;table.insert(u,v)return u end end;local function E(type)return function(D,u)u=u or{}local v=type and type(D,u)or D;u[v]=true;return u end end;local function F(G)return function(b)return table.concat(b,G or' ')end end;local function H(I,J)return function(K)K=shell.resolve(K)if not J and I:find('w')and fs.exists(K)then error(string.format('File exists: %s',K))end;return fs.open(K,I)end end;local function string(L,M,N)if L and type(L)~='number'then error(string.format("bad argument #1 to 'parseArgs.types.string' (number or nil expected, got %s)",type(L)))end;return function(D)if type(L)=='number'then if L<0 then D=D:lower()elseif L>0 then D=D:upper()end end;if M and N then return D:gsub(M,N)end;return D end end;local function O(P,Q,R)return function(D)local v=tonumber(D)if R and not v or P and v<P or Q and v>Q then error(string.format('Invalid number: %s',D))end;if P then v=math.max(P,v)end;if Q then v=math.min(Q,v)end;return v end end;local function S(T)return function(D)local U=peripheral.wrap(D)if U then local j=type(T)if j=='string'then if peripheral.hasType(U,T)then return U end elseif j=='table'then for l,i in ipairs(T)do if peripheral.hasType(U,i)then return U end end elseif j=='function'then if T(peripheral)then return U end end end;error(string.format('Invalid peripheral: %s',D))end end;return setmetatable({__name='args',__version='2.0.0',parseArgs=a,types={array=C,concat=F,file=H,set=E,string=string,number=O,peripheral=S}},{__call=function(l,...)return a(...)end})end)()
local Eventloop = (function()local a=require('cc.expect')local b={__name='eventloop',__version='1.0.0'}b.__index=b;setmetatable(b,{__call=function(c)return setmetatable({_handlers={},_processors={},_tasks={},_taskEventQueued=false,_preventTerminate=false,_currentTime=os.clock()},b)end})function b:CurrentTime()return self._currentTime end;function b:PreventTerminate()self._preventTerminate=true end;function b:AddHandler(d,e)a(1,d,'string')a(2,e,'function','table','thread')if type(e)=='table'and getmetatable(e).__call==nil then error(string.format('bad argument #%d (callable type expected, got plain table)',index),2)end;self._handlers[d]=self._handlers[d]or{}table.insert(self._handlers[d],e)return e end;function b:RemoveHandler(d,e)a(1,d,'string')a(2,e,'function','table','thread')if type(e)=='table'and getmetatable(e).__call==nil then error(string.format('bad argument #%d (callable type expected, got plain table)',index),2)end;self._handlers[d]=self._handlers[d]or{}for f,g in ipairs(self._handlers[d])do if g==e then table.remove(self._handlers[d],f)return true end end;return false end;function b:AddProcessor(h)a(1,h,'function','table','thread')if type(h)=='table'and getmetatable(h).__call==nil then error(string.format('bad argument #%d (callable type expected, got plain table)',index),2)end;table.insert(self._processors,{callable=h,filter=nil})return h end;function b:RemoveProcessor(h)a(1,h,'function','table','thread')if type(h)=='table'and getmetatable(h).__call==nil then error(string.format('bad argument #%d (callable type expected, got plain table)',index),2)end;for f,g in ipairs(self._processors)do if g.callable==h then table.remove(self._processors,f)return true end end;return false end;function b:QueueTask(i,...)if not self._taskEventQueued then self._taskEventQueued=true;os.queueEvent('eventloop_task')end;table.insert(self._tasks,{func=i,args=table.pack(...)})end;function b:InternalRunTask()self._taskEventQueued=false;local j=table.remove(self._tasks,1)if not j then return end;local k,l=xpcall(j.func,debug.traceback,table.unpack(j.args))if not k then os.queueEvent('eventloop_error',l)end;if#self._tasks>0 then self._taskEventQueued=true;os.queueEvent('eventloop_task')end end;function b:InternalCallHandlers(d,...)local m=self._handlers[d]if not m then return end;local f=1;while f<=#m do local e=m[f]local k,n;local o=false;if type(e)=='thread'then k,n=coroutine.resume(e,...)o=coroutine.status(e)=='dead'else k,n=xpcall(e,debug.traceback,...)end;if not k then os.queueEvent('eventloop_error',n)end;if not k or o then table.remove(m,f)else f=f+1 end end end;function b:InternalCallProcessors(d,...)local p=self._processors;local f=1;while f<=#p do local h=p[f]local q,r=h.callable,h.filter;if r==nil or r==d or r=='terminate'then local k,n;local s=false;if type(q)=='thread'then k,n=coroutine.resume(q,d,...)s=coroutine.status(q)=='dead'else k,n=xpcall(q,debug.traceback,d,...)end;if not k then os.queueEvent('eventloop_error',n)else h.filter=n end;if not k or s then table.remove(p,f)else f=f+1 end end end end;function b:RunOnce()local t={os.pullEventRaw()}local d=table.remove(t,1)self._currentTime=os.clock()if d=='eventloop_task'then self:InternalRunTask()return d,t end;self:InternalCallHandlers(d,table.unpack(t))self:InternalCallProcessors(d,table.unpack(t))return d,t end;function b:RunForever()self._run=true;os.queueEvent('eventloop_run')while self._run do local d=self:RunOnce()if d=='terminate'then if self._preventTerminate then self._preventTerminate=false else break end end end;os.queueEvent('eventloop_stop')end;function b:Stop()if self._run then self._run=false end end;return b;end)()
local Timers = (function()local a=require('cc.expect')local b={__name='timers',__version='2.0.0',__eventloop=nil,__timers={}}local c={GetHandler=function(self)return self._handler end,GetInterval=function(self)return self._interval end,GetRemainingRepetitions=function(self)return self._repetitions end,GetRemainingTime=function(self)return self._remainder or(self._nextAt and self._nextAt-os.clock()or self._interval)end,GetStartTime=function(self)return self._startedAt end,IsRunning=function(self)return self._id~=nil end,Execute=function(self,d)d=d==nil and true or d;local e,f=pcall(self._handler)if not e then os.queueEvent('timer_error',f,self)end;if self._repetitions~=-1 then self._repetitions=self._repetitions-1;if self._repetitions==0 then return end end;return self end,InternalStartTimer=function(self,g)if self._id then return end;local h=os.clock()local i=g and self._interval or(self._remainder or self._interval)local j=os.startTimer(i)b.__timers[j]=self;self._id=j;self._startedAt=h;self._nextAt=h+i;self._remainder=nil end,InternalCancelTimer=function(self,g)if self._id then os.cancelTimer(self._id)b.__timers[self._id]=nil;self._id=nil end;if not g then local k=self._nextAt and self._nextAt-os.clock()or 0.0;if k>0.0 then self._remainder=k end end;self._startedAt=nil;self._nextAt=nil end,Modify=function(self,l,m,n)if l then a.range(a(1,l,'number'),0.05)self._interval=l end;if m then a.range(a(2,m,'number'),0)self._repetitions=m end;if n and(self._repetitions==-1 or self._repetitions>0)then self:Restart()end;return self end,OverrideRemainder=function(self,o)local k=math.max(0.0,math.min(o,self._interval))if self:IsRunning()then self:InternalCancelTimer()self._remainder=k;self:InternalStartTimer()else self._remainder=k end end,Pause=function(self)if not self._remainder and self._id then self:InternalCancelTimer(false)end;return self end,Resume=function(self)if self._remainder and not self._id then self:InternalStartTimer(false)end;return self end,Restart=function(self)self:InternalCancelTimer(true)self:InternalStartTimer(true)return self end,Stop=function(self)self:InternalCancelTimer(true)return self end}c.__index=c;function b.internalEventloopTimerHandler(j)local p=b.__timers[j]b.__timers[j]=nil;if p then p._id=nil;p:Execute()if p._repetitions~=0 then p:InternalStartTimer(true)end end end;function b.setEventloop(q)if b.__eventloop then b.__eventloop:RemoveHandler('timer',b.internalEventloopTimerHandler)b.__eventloop=nil end;if q then b.__eventloop=q;b.__eventloop:AddHandler('timer',b.internalEventloopTimerHandler)end end;function b.create(r,s,t)a.range(a(1,r,'number'),0.05)a.range(a(2,s,'number'),-1)a(3,t,'function')local p=setmetatable({_interval=r,_repetitions=math.floor(s),_handler=t,_id=nil,_startedAt=nil,_nextAt=nil},c)if p._repetitions~=0 then p:InternalStartTimer(true)end;return p end;return b;end)()
local Promise = (function()local a={__name='promise',__version='1.0.0',__eventloop=nil,__timeouts={},__creationTraces=true,CANCELED=-1,PENDING=0,RESOLVED=1,REJECTED=2}setmetatable(a,{__call=function(b,c)local d=setmetatable({_status=a.PENDING,_value=nil,_onResolved={},_onRejected={},_createdAt=nil},a)if a.__creationTraces then d._createdAt=debug.traceback(2)end;if c then local e,f=pcall(c,function(g)d:Resolve(g)end,function(g)d:Reject(g)end)if not e then d:Reject(f)end end;return d end})a.__index=a;function a.enableCreationTrace(h)a.__creationTraces=not not h end;function a.internalEventloopTimerHandler(i)local j=a.__timeouts[i]a.__timeouts[i]=nil;if j then a.resolve(j.value):Then(j.resolve,j.reject)end end;function a.setEventloop(k)if a.__eventloop then a.__eventloop:RemoveHandler('timer',a.internalEventloopTimerHandler)a.__eventloop=nil end;if k then a.__eventloop=k;a.__eventloop:AddHandler('timer',a.internalEventloopTimerHandler)end end;function a.resolve(l)if type(l)=='table'then if getmetatable(l)==a then return l elseif l.Then then return a(function(m,n)l:Then(m,n)end)end end;local o=a()o._status=a.RESOLVED;o._value=l;return o end;function a.reject(l)local o=a()o._status=a.REJECTED;o._value=l;return o end;function a.all(p)return a(function(m,n)local q=#p;local r={}if q==0 then m(r)else for s,o in ipairs(p)do o=a.resolve(o)o:Then(function(l)r[s]=l;q=q-1;if q==0 then m(r)end end,n)end end end)end;function a.any(p)return a(function(m,n)local q=#p;local t={}if q==0 then n('empty set')else for s,o in ipairs(p)do o=a.resolve(o)o:Then(m,function(l)t[s]=l;q=q-1;if q==0 then n(t)end end)end end end)end;function a.race(p)return a(function(m,n)local q=#p;if q==0 then return else for s,o in ipairs(p)do o=a.resolve(o)o:Then(function(l)m(l)end,function(f)n(f)end)end end end)end;function a.delay(u,l)if not a.__eventloop then error('No eventloop to listen for timer events')end;return a(function(m,n)a.__timeouts[os.startTimer(u)]={resolve=m,reject=n,value=l}end)end;function a:CreatedAt()return self._createdAt end;function a:Status()return self._status end;function a:Resolve(l)if self._status==a.PENDING then self._status=a.RESOLVED;self._value=l;for b,v in ipairs(self._onResolved)do v(l)end end end;function a:Reject(l)if self._status==a.PENDING then self._status=a.REJECTED;self._value=l;if#self._onRejected==0 then os.queueEvent('promise_unhandled_rejection',l,self._createdAt)else for b,w in ipairs(self._onRejected)do w(l)end end end end;function a:Cancel()if self._status==a.PENDING then self._status=a.CANCELED;return true end;return false end;function a:InternalThenChaining(x,m,n)local e,f=pcall(function()local y=x(self._value)if type(y)=='table'and y.Then then y:Then(m,n)else m(y)end end)if not e then n(f)end end;function a:Then(v,w)return a(function(m,n)if self._status==a.PENDING then if v then table.insert(self._onResolved,function()self:InternalThenChaining(v,m,n)end)end;if w then table.insert(self._onRejected,function()self:InternalThenChaining(w,m,n)end)end elseif self._status==a.RESOLVED then if v then self:InternalThenChaining(v,m,n)end elseif self._status==a.REJECTED then if w then self:InternalThenChaining(w,m,n)end end end)end;function a:Catch(w)return self:Then(nil,w)end;function a:Finally(z)local c=function()z()end;self:Then(c,c)return self end;function a:Timeout(u,f)if not a.__eventloop then error('No eventloop to listen for timer events')end;return a.race({self,a.delay(u,a.reject(f or'timeout'))})end;return a;end)()
local Panel = (function()local a=term.current()local b=nil;local c={}local function d()return term.getCursorBlink(),term.getTextColor(),term.getBackgroundColor(),term.getCursorPos()end;local function e(f,g,h,i,j)term.setCursorBlink(f)term.setTextColor(g)term.setBackgroundColor(h)term.setCursorPos(i,j)end;local k={__name='panel',__version='2.0.0',__is_panel=true,__base=nil,__eventloop=nil,__focus=nil,__capturing_global={},__capturing_hierarchial={},__window_map=setmetatable({},{__mode='kv'})}local function l(term,i,j,m,n,o)term=term or a;o=o or k;local p={_window=window.create(term,i,j,m,n,false),_parent=nil,_children={},_keyboard_input=false}p._as_string=tostring(p):sub(8)setmetatable(p,o)k.__window_map[term]=p;return p end;local q={__call=function(o,r,i,j,m,n,s)if r then k.expectPanel(1,r)else r=b end;local p=l(r and r._window or(b and b._window or a),i,j,m,n,o)if p.Init then if r then k.expectPanel(1,r,2)else r=b end;p._parent=r;p:Init(r,i,j,m,n,s)end;return p end}setmetatable(k,q)k.__index=k;function k:__tostring()return string.format('%s: %s',self._name or self.__name or'table',self._as_string or'<unknown>')end;function k.subclass(t)local o=setmetatable({__name=t,__base=k},q)o.__index=function(u,v,w)return rawget(o,v)or k[v]end;return o end;function k.isPanel(x)return x and type(x)=='table'and(x.__is_panel or getmetatable(x)==k)end;function k.expectPanel(y,w,z)if not k.isPanel(w)then local A=type(w)error(string.format('bad argument #%d (nil or panel table expected, got %s)',y,A=='table'and'invalid table'or A),(z or 1)+1)end end;function k.getRoot()return b end;function k.getAt(i,j,B,C)B=B or b;C=C or{}if B._children and#B._children>0 then table.insert(C,B)C[B]=true;for D,E in ipairs(B._children)do local F,G=E._window.getPosition()local H,I=E._window.getSize()local J,K=i-(F-1),j-(G-1)if J>=1 and K>=1 and J<=H and K<=I then local L,M,N=k.getAt(J,K,E,C)if L then return L,M,N,C end end end end;return B,i,j,C end;function k.getByWindow(window)return k.__window_map[window]end;function k.fromWindow(window,O)local p=k.getByWindow(window)if not p then p=l(window,1,1,window.getSize())if O~=false then local P,Q,R,S,T=d()p:SetVisible(true)e(P,Q,R,S,T)end end;return p end;function k.fromMonitor(U,O)U=type(U)~='string'and peripheral.wrap('monitor')or U;local x=k.fromWindow(U,O)c[peripheral.getName(U)]=x;return x end;function k.internalChangeFocus(x)if k.__focus==x then return end;local V=k.__focus;k.__focus=nil;if x and x:AcceptsKeyboardInput()then k.__focus=x;if x.OnFocus then x:OnFocus(V)end end;if V and V.OnBlur then V:OnBlur(x)end end;function k.internalBuildEventHandler(W,X,Y)if X then return function(...)local Z={...}local _=Y and c[Z[Y]]or b;local a0,S,T,a1=k.getAt(Z[X],Z[X+1],_)Z[X],Z[X+1]=S,T;for a2,D in pairs(k.__capturing_global)do if a2~=a0 and a2[W]then a2[W](a2,table.unpack(Z))end end;for a2,D in pairs(k.__capturing_hierarchial)do if a2~=a0 and a1[a2]and a2[W]then a2[W](a2,table.unpack(Z))end end;if a0 then k.internalChangeFocus(a0)if a0[W]then a0[W](a0,table.unpack(Z))end end end end;return function(...)for a2,D in pairs(k.__capturing_global)do if a2[W]then a2[W](a2,...)end end;local a3=k.__focus;if a3 and a3[W]then a3[W](a3,...)end end end;local a4={eventloop_run=function()local m,n=a.getSize()b:Reposition(1,1,m,n)end,term_resize=function()local m,n=a.getSize()b:Reposition(1,1,m,n)end,monitor_resize=function(t)local U=peripheral.wrap(t)if not U then return end;local x=c[t]if not x then return end;local m,n=U.getSize()x:Reposition(1,1,m,n)end,monitor_touch=k.internalBuildEventHandler('OnMonitorTouch',2,1),mouse_click=k.internalBuildEventHandler('OnMouseClick',2),mouse_drag=k.internalBuildEventHandler('OnMouseDrag',2),mouse_scroll=k.internalBuildEventHandler('OnMouseScroll',2),mouse_up=k.internalBuildEventHandler('OnMouseUp',2),key=k.internalBuildEventHandler('OnKey'),key_up=k.internalBuildEventHandler('OnKeyUp'),char=k.internalBuildEventHandler('OnChar'),paste=k.internalBuildEventHandler('OnPaste')}function k.internalEventloopProcessor(a5,...)local a6=a4[a5]if a6 then local a7,a8=xpcall(a6,debug.traceback,...)if not a7 then os.queueEvent('gui_error',a8,a5)end end;local a9=k.__focus;if a9 and a9:GetCursorBlink()and not term.getCursorBlink()then a9:RestoreCursor()end end;function k.getEventloop()return k.__eventloop end;function k.setEventloop(aa)if k.__eventloop then k.__eventloop:RemoveProcessor(k.internalEventloopProcessor)k.__eventloop=nil end;if aa then k.__eventloop=aa;k.__eventloop:AddProcessor(k.internalEventloopProcessor)end end;function k:Init(r,i,j,m,n,s)if r then k.expectPanel(1,r)else r=b end;if r then r:AddChild(self)end;if s~=false then local P,Q,R,S,T=d()self._window.setVisible(true)e(P,Q,R,S,T)end end;function k:Capture(ab,ac)ab=ab==nil and true or ab;ac=ac==nil and false or ac;if ab then k.__capturing_global[self]=true else k.__capturing_global[self]=nil end;if ac then k.__capturing_hierarchial[self]=true else k.__capturing_hierarchial[self]=nil end end;function k:SetName(t)self._name=t or'panel'return self end;function k:GetName()return self._name end;function k:GetWindow()return self._window end;function k:GetParent()return self._parent end;function k:SetParent(r)local i,j=self._window.getPosition()return self:Reposition(i,j,nil,nil,r)end;function k:GetAbsolutePosition()local i,j=self:GetPosition()local r=self._parent;while r do local ad,ae=r:GetPosition()i,j=i+ad-1,j+ae-1;r=r:GetParent()end;return i,j end;function k:Reposition(...)local Z=table.pack(...)local i,j,m,n,r=table.unpack(Z)if r then k.expectPanel(1,r)elseif Z.n>=5 and not r then r=b end;local af=nil;if r then af=self._parent;self._parent=r end;self._window.reposition(i,j,m,n,r and r._window)if af then af:RemoveChild(self,false)end;if r then r:AddChild(self,false)end;if self.OnReposition then local i,j=self._window.getPosition()local m,n=self._window.getSize()local r=self._parent;self:OnReposition(i,j,m,n,r)end;return self end;function k:EnableKeyboardInput()self._keyboard_input=true;return self end;function k:DisableKeyboardInput()self._keyboard_input=false;return self end;function k:AcceptsKeyboardInput()return self._keyboard_input end;function k:GetChildren()return self._children end;function k:AddChild(E,ag)ag=ag==nil and true or ag;table.insert(self._children,E)if ag and E._parent~=self then E:SetParent(self)end;return self end;function k:RemoveChild(E,ag)ag=ag==nil and true or ag;for ah,ai in ipairs(self._children)do if ai==E then table.remove(self._children,ah)if ag and E._parent==self then E:SetParent()end;break end end;return self end;function k:RemoveChildren()for D,E in ipairs(self._children)do E._parent=nil;E:Remove()end;self._children={}return self end;function k:Remove()self:RemoveChildren()if self._parent then self._parent:RemoveChild(self)self._parent=nil end end;function k:Focus()k.internalChangeFocus(self)return self end;function k:Blur()if k.__focus==self then k.internalChangeFocus(nil)end;return self end;function k:OnMonitorTouch(aj,i,j)if self.OnClick then self:OnClick(nil,i,j,aj)end end;function k:OnMouseClick(ak,i,j)if self.OnClick then self:OnClick(ak,i,j,nil)end end;function k:SetColors(g,h)self._window.setTextColor(g)self._window.setBackgroundColor(h)return self end;function k:GetColors()return self._window.getTextColor(),self._window.getBackgroundColor()end;function k:DrawBorder(g,h)self._window.restoreCursor()g=colors.toBlit(g or self._window.getTextColor())h=colors.toBlit(h or self._window.getBackgroundColor())local m,n=self._window.getSize()local al,am=g:rep(m),h:rep(m)self._window.setCursorPos(1,1)self._window.blit(string.char(156)..string.char(140):rep(m-2)..string.char(148),al,am)for j=2,n-1 do self._window.setCursorPos(1,j)self._window.blit(string.char(149),g,h)self._window.setCursorPos(m,j)self._window.blit(string.char(149),g,h)end;self._window.setCursorPos(1,n)self._window.blit(string.char(131):rep(m-1)..string.char(129),al,am)return self end;function k:Redraw(an)local P,Q,R,S,T=d()self:InternalRedraw(an)e(P,Q,R,S,T)return self end;function k:InternalRedraw(an)self._window.redraw()if an then for D,E in ipairs(self._children)do E:InternalRedraw(an)end end;return self end;for D,ao in ipairs({'write','blit'})do local v=ao:sub(1,1):upper()..ao:sub(2)k[v..'At']=function(self,i,j,...)self._window.restoreCursor()self._window.setCursorPos(i,j)self._window[ao](...)return self end end;for D,ao in ipairs({'blit','clear','clearLine','redraw','scroll','setBackgroundColor','setBackgroundColour','setCursorBlink','setCursorPos','setPaletteColor','setPaletteColour','setTextColor','setTextColour','setVisible','write'})do local v=ao:sub(1,1):upper()..ao:sub(2)k[v]=function(self,...)self._window.restoreCursor()self._window[ao](...)return self end end;for D,ao in ipairs({'getBackgroundColor','getBackgroundColour','getCursorBlink','getCursorPos','getLine','getPaletteColor','getPaletteColour','getPosition','getSize','getTextColor','getTextColour','isColor','isColour','isVisible','restoreCursor'})do local v=ao:sub(1,1):upper()..ao:sub(2)k[v]=function(self,...)return self._window[ao](...)end end;b=k.fromWindow(a,true)return k;end)()
local Controls = (function()local Panel=Panel or require('/simple_gui')local a=Panel.subclass('label')function a:Init(b,c,d,e,f,g)Panel.Init(self,b,c,d,e,f,g)self._text=nil;self._alignment=4 end;function a:GetText()return self._text end;function a:SetText(h)self._text=h;return self:Update()end;function a:GetAlignment()return self._alignment end;function a:SetAlignment(i)self._alignment=i;return self:Update()end;function a:CalculateAlignment()local e,f=self:GetSize()local j=string.len(self._text or'')local k=(self._alignment-1)%3+1;local l=math.floor((self._alignment-1)/3)+1;local c,d=1,1;if k==2 then c=math.floor(e/2-j/2+0.5)elseif k==3 then c=e-math.max(0,j-1)end;if l==2 then d=math.floor(f/2+0.5)elseif l==1 then d=f end;c,d=math.max(1,math.min(c,e)),math.max(1,math.min(d,f))return c,d end;function a:Update()self:Clear()if not self._text or#self._text==0 then return self end;local c,d=self:CalculateAlignment()self:WriteAt(c,d,self._text)return self end;function a:SetColors(m,n)local o=Panel.SetColors(self,m,n)self:Update()return o end;function a:SetColors(m,n)local o=Panel.SetColors(self,m,n)self:Update()return o end;function a:SetBackgroundColor(p)local o=self:SetBackgroundColor(p)self:Update()return o end;function a:SetBackgroundColour(q)local o=self:SetBackgroundColour(q)self:Update()return o end;function a:SetTextColor(p)local o=self:SetTextColor(p)self:Update()return o end;function a:SetTextColour(q)local o=self:SetTextColour(q)self:Update()return o end;local r=Panel.subclass('numwang')function r:Init(b,c,d,e,f,g)Panel.Init(self,b,c,d,e,f,g)self._value=0;self._step=1;self._min=-math.huge;self._max=math.huge;self._format='%d'self._label=a(self,3,1,e-4,1):SetAlignment(5)self:WriteAt(1,1,string.char(17))self:WriteAt(e,1,string.char(16))self:Update()end;function r:GetValue()return self._value end;function r:SetValue(s)self:Update(s)return self end;function r:Update(s)local t=self._value;local u=math.max(self._min,math.min(s or self._value,self._max))self._value=u;self._label:SetText(string.format(self._format,self._value))if self.OnChange and u~=t then self:OnChange(u,t)end;return self end;function r:GetStep()return self._step end;function r:SetStep(v)self._step=v;return self:Update(math.floor(self._value/v)*v)end;function r:GetLimits()return self._min,self._max end;function r:SetLimits(w,x)self._min=w;self._max=x;return self:Update()end;function r:GetFormat()return self._format end;function r:SetFormat(y)self._format=y;return self:Update()end;function r:OnClick(z,c,d,A)local e,B=self:GetSize()self:Update(c<e/2 and self._value-self._step or self._value+self._step)end;function r:OnReposition(c,d,e,f,b)self:Clear()self._label:Reposition(3,1,e-4,1)self:WriteAt(1,1,string.char(17))self:WriteAt(e,1,string.char(16))self:Update()end;local C=Panel.subclass('input')function C:Init(b,c,d,e,f,g)Panel.Init(self,b,c,d,e,f,g)self:EnableKeyboardInput()self:SetCursorBlink(true)self._prefix=nil;self._value=''self._caretPos=0;self._scroll=0;self._replaceChar=nil;self._history=nil;self._historyIndex=nil;self._completeHandler=nil;self._completions=nil;self._completionIndex=nil;self:Update(true)end;function C:OnFocus()self:SetCursorBlink(true)end;function C:GetPrefix()return self._value end;function C:SetPrefix(D)self:Update(true)self._prefix=tostring(D)self:Update()return self end;function C:GetValue()return self._value end;function C:SetValue(E)self:Update(true)self._value=tostring(E)self._caretPos=#self._value;self:CalculateCompletions()self:Update()return self end;function C:GetCaretPos()return self._caretPos end;function C:SetCaretPos(F)self:Update(true)self._caretPos=math.max(0,math.min(F,#self._value))self:CalculateCompletions()self:Update()return self end;function C:GetReplacementChar()return self._replaceChar end;function C:SetReplacementChar(G)self:Update(true)self._replaceChar=string.sub(G,1,1)self:Update()return self end;function C:GetHistory()return self._history end;function C:SetHistory(H)self._history=H;self._historyIndex=nil;return self end;function C:GetCompletionHandler()return self._completeHandler end;function C:SetCompletionHandler(I)self:ClearCompletions()self._completeHandler=I;self:CalculateCompletions()return self end;function C:CalculateCompletions()self._completions=nil;self._completionIndex=nil;if self._completeHandler and self._caretPos==#self._value then local J=self._completeHandler(self._value)if J and#J>0 then self._completions=J;self._completionIndex=1 end end end;function C:ApplyCompletion()if not self._completionIndex then return end;self:Update(true)local K=self._completions[self._completionIndex]local L=self._value;local E=self._value..K;self._value=E;self._caretPos=#E;self:CalculateCompletions()self:Update()if self._value~=L then if self.OnChange then self:OnChange(self._value,L)end end end;function C:ClearCompletions()self._completions=nil;self._completionIndex=nil end;function C:Update(M)local e,B=self:GetSize()local N=self._caretPos;local O=self._prefix and#self._prefix or 0;local P=N-self._scroll;if 1+O+P>=e then self._scroll=1+O+N-e elseif P<0 then self._scroll=N end;if self._prefix then local m,n=string.rep('7',#self._prefix),string.rep(colors.toBlit(self:GetBackgroundColor()),#self._prefix)self:BlitAt(1,1,self._prefix,m,n)else self:SetCursorPos(1,1)end;local Q=M and' 'or self._replaceChar;if Q then self:Write(string.rep(Q,math.max(#self._value-self._scroll,0)))else self:Write(string.sub(self._value,self._scroll+1))end;if self._completionIndex then local K=self._completions[self._completionIndex]local R,S;if not M then R=self:GetTextColor()S=self:GetBackgroundColor()self:SetTextColor(colors.white)self:SetBackgroundColor(colors.gray)end;if Q then self:Write(string.rep(Q,#K))else self:Write(K)end;if not M then self:SetTextColor(R)self:SetBackgroundColor(S)end end;self:SetCursorPos(1+O+N-self._scroll,1)end;function C:OnMouseClick(z,c,d)if z~=1 then return end;local e,B=self:GetSize()local O=self._prefix and#self._prefix or 0;if c>=1+O and c<=e and d==1 then self._caretPos=math.min(math.max(self._scroll+c-(1+O),0),#self._value)self:Update()end end;C.OnMouseDrag=OnMouseClick;function C:OnKey(T,U)if T==keys.enter or T==keys.numPadEnter then if self._completionIndex then self:Update(true)self:ClearCompletions()self:Update()end;if self._historyIndex then self._historyIndex=nil end;self:Blur()if self.OnEnter then self:OnEnter(self._value)end elseif T==keys.left then if self._caretPos>0 then self:Update(true)self._caretPos=self._caretPos-1;self:CalculateCompletions()self:Update()end elseif T==keys.right then if self._caretPos<#self._value then self:Update(true)self._caretPos=self._caretPos+1;self:CalculateCompletions()self:Update()else self:ApplyCompletion()end elseif T==keys.up or T==keys.down then if self._completionIndex then self:Update(true)if T==keys.up then self._completionIndex=self._completionIndex-1;if self._completionIndex<1 then self._completionIndex=#self._completions end elseif T==keys.down then self._completionIndex=self._completionIndex+1;if self._completionIndex>#self._completions then self._completionIndex=1 end end;self:Update()elseif self._history then self:Update(true)if T==keys.up then if self._historyIndex==nil then if#self._history>0 then self._historyIndex=#self._history end elseif self._historyIndex>1 then self._historyIndex=self._historyIndex-1 end else if self._historyIndex==#self._history then self._historyIndex=nil elseif self._historyIndex~=nil then self._historyIndex=self._historyIndex+1 end end;local L=self._value;if self._historyIndex then self._value=self._history[self._historyIndex]self._caretPos,self._scroll=#self._value,0 else self._value=''self._caretPos,self._scroll=0,0 end;self:ClearCompletions()self:Update()if self._value~=L then if self.OnChange then self:OnChange(self._value,L)end end end elseif T==keys.backspace then if self._caretPos>0 then self:Update(true)local E,V=self._value,self._caretPos;self._value=string.sub(E,1,V-1)..string.sub(E,V+1)self._caretPos=V-1;if self._scroll>0 then self._scroll=self._scroll-1 end;self:CalculateCompletions()self:Update()if self._value~=E then if self.OnChange then self:OnChange(self._value,E)end end end elseif T==keys.home then if self._caretPos>0 then self:Update(true)self._caretPos=0;self:CalculateCompletions()self:Update()end elseif T==keys.delete then if self._caretPos<#self._value then self:Update(true)local E,V=self._value,self._caretPos;self._value=string.sub(E,1,V)..string.sub(E,V+2)self:CalculateCompletions()self:Update()if self._value~=E then if self.OnChange then self:OnChange(self._value,E)end end end elseif T==keys['end']then if self._caretPos<#self._value then self:Update(true)self._caretPos=#self._value;self:CalculateCompletions()self:Update()end elseif T==keys.tab then self:ApplyCompletion()end end;function C:OnChar(h)local L=self._value;self:Update(true)self._value=string.sub(self._value,1,self._caretPos)..h..string.sub(self._value,self._caretPos+1)self._caretPos=self._caretPos+1;self:CalculateCompletions()self:Update()if self._value~=L then if self.OnChange then self:OnChange(self._value,L)end end end;function C:OnPaste(h)local L=self._value;self:Update(true)self._value=string.sub(self._value,1,self._caretPos)..h..string.sub(self._value,self._caretPos+1)self._caretPos=self._caretPos+#h;self:CalculateCompletions()self:Update()if self._value~=L then if self.OnChange then self:OnChange(self._value,L)end end end;local W=Panel.subclass('process')function W:Init(b,c,d,e,f,g)Panel.Init(self,b,c,d,e,f,g)self:EnableKeyboardInput()self._thread=nil;self._filter=nil;self._terminal=nil;self._processor=nil;self._terminate_sent=nil end;local X={term_resize=true,monitor_touch=true,mouse_click=true,mouse_drag=true,mouse_scroll=true,mouse_up=true,key=true,key_up=true,char=true,paste=true}function W:Launch(Y,Z,...)Z=shell.resolveProgram(Z)if not Z then error(string.format('Program %s not found',Z))end;local _=table.pack(...)local a0={__index=Y or _G}local Y=setmetatable({},a0)if settings.get('bios.strict_globals',false)then Y._ENV=Y;a0.__newindex=function(B,a1)error('Attempt to create global '..tostring(a1),2)end end;local I,a2=loadfile(Z,nil,Y)if not I then return false,a2 end;local a3=self:GetWindow()local a4={}for a5 in pairs(term.native())do a4[a5]=a3[a5]end;self._terminal=a4;self._thread=coroutine.create(function()I(table.unpack(_))end)self._terminate_sent=false;local a6=Panel.getEventloop()self._processor=a6:AddProcessor(function(a7,...)if not self._thread or coroutine.status(self._thread)=='dead'then self._processor=nil;error('nil or dead thread')end;if X[a7]or self._filter then return end;self:InternalResume(a7,...)end)self:InternalResume()return true end;function W:InternalResume(a7,...)if not self._thread then return end;if self._filter~=nil and a7~=self._filter and a7~='terminate'then return end;if a7=='terminate'then self._terminate_sent=true end;term.redirect(self._terminal)local a8,a9=coroutine.resume(self._thread,a7,...)self._terminal=term.current()if not a8 or coroutine.status(self._thread)=='dead'then if not a8 and self.OnTerminate then self:OnTerminate(a9,debug.traceback(self._thread))end;local a6=Panel.getEventloop()a6:RemoveProcessor(self._processor)self._thread=nil;self._filter=nil;self._terminal=nil;self._terminate_sent=nil else self._filter=a9 end end;function W:Status()return self._thread and coroutine.status(self._thread)or'dead'end;function W:Terminate()if not self._terminate_sent then self:InternalResume('terminate')else end end;function W:OnReposition(c,d,e,f,b)self:InternalResume('term_resize')end;function W:OnMonitorTouch(aa,c,d)self:InternalResume('monitor_touch',aa,c,d)end;function W:OnMouseClick(z,c,d)self:InternalResume('mouse_click',z,c,d)end;function W:OnMouseDrag(z,c,d)self:InternalResume('mouse_drag',z,c,d)end;function W:OnMouseScroll(ab,c,d)self:InternalResume('mouse_scroll',ab,c,d)end;function W:OnMouseUp(z,c,d)self:InternalResume('mouse_up',z,c,d)end;function W:OnKey(T,U)self:InternalResume('key',T,U)end;function W:OnKeyUp(T)self:InternalResume('key_up',T)end;function W:OnChar(h)self:InternalResume('char',h)end;function W:OnPaste(h)self:InternalResume('paste',h)end;local ac=Panel.subclass('scrollbar')local ad=string.char(16)local ae=string.char(17)local af=string.char(30)local ag=string.char(31)local ah=string.char(4)function ac:Init(b,c,d,e,f,g)Panel.Init(self,b,c,d,e,f,g)self._direction=false;self._value=0;self._delta=1.0/(f-3)self:Update()end;function ac:GetValue()return self._value end;function ac:SetValue(s)self:Update(s)return self end;function ac:IsHorizontal()return self._direction end;function ac:IsVertical()return not self._direction end;function ac:SetHorizontal()self._direction=true;self:Update()return self end;function ac:SetVertical()self._direction=false;self:Update()return self end;function ac:Update(s)local t=self._value;local u=math.max(0.0,math.min(s or t,1.0))self._value=u;self:Clear()local e,f=self:GetSize()local F=2+self._value/self._delta;if self._direction then self:WriteAt(1,1,ae)self:WriteAt(e,1,ad)self:WriteAt(F,1,ah)else self:WriteAt(1,1,af)self:WriteAt(1,f,ag)self:WriteAt(1,F,ah)end;if self.OnChange and u~=t then self:OnChange(u,t)end end;function ac:UpdateFromClick(c,d)local e,f=self:GetSize()if self._direction then if c==1 then self:UpdateFromDirection(-1)return elseif c==e then self:UpdateFromDirection(1)return end;self:Update(math.max(0.0,math.min((c-2)/(e-3),1.0)))return else if d==1 then self:UpdateFromDirection(-1)return elseif d==f then self:UpdateFromDirection(1)return end;self:Update(math.max(0.0,math.min((d-2)/(f-3),1.0)))return end end;function ac:UpdateFromDirection(ab)self:Update(math.max(0.0,math.min(self._value+ab*self._delta,1.0)))end;function ac:OnClick(z,c,d,aa)self:UpdateFromClick(c,d)end;function ac:OnMouseDrag(z,c,d)self:UpdateFromClick(c,d)end;function ac:OnMouseScroll(ab,c,d)self:UpdateFromDirection(ab)end;function ac:OnReposition(c,d,e,f,b)if self._direction then self._delta=1.0/(e-3)else self._delta=1.0/(f-3)end;self:Update()end;local ai=Panel.subclass('listlayout')function ai:Init(b,c,d,e,f,g)Panel.Init(self,b,c,d,e,f,g)self._direction=false;self._spacing=0 end;function ai:AddChild(aj,ak)local o=Panel.AddChild(self,aj,ak)self:Update()return o end;function ai:RemoveChild(aj,ak)local o=Panel.RemoveChild(self,aj,ak)self:Update()return o end;function ai:IsHorizontal()return self._direction end;function ai:IsVertical()return not self._direction end;function ai:SetHorizontal()self._direction=true;self:Update()return self end;function ai:SetVertical()self._direction=false;self:Update()return self end;function ai:GetSpacing()return self._spacing end;function ai:SetSpacing(al)self._spacing=al;return self end;function ai:Update()self._updating=true;local c,d=self:GetPosition()local e,f=self:GetSize()local am=self:GetChildren()if self._direction then local an=1;for ao,ap in ipairs(am)do local aq,ar=ap:GetPosition()local as,at=ap:GetSize()if aq~=an or ar~=1 or at~=f then ap:Reposition(an,1,as,f)end;an=an+as+self._spacing end;self:Reposition(c,d,an-1-self._spacing,f)else local au=1;for ao,ap in ipairs(am)do local aq,ar=ap:GetPosition()local as,at=ap:GetSize()if aq~=1 or ar~=au or as~=e then ap:Reposition(1,au,e,at)end;au=au+at+self._spacing end;self:Reposition(c,d,e,au-1-self._spacing)end;self:Redraw(true)self._updating=false end;function ai:OnReposition(c,d,e,f,b)if not self._updating then self:Update()end end;local av=Panel.subclass('scrolllayout')function av:Init(b,c,d,e,f,g)Panel.Init(self,b,c,d,e,f,g)self._container=ai(self,1,1,e-1,f)self._scrollbar=ac(self,e,1,1,f)function self._scrollbar.OnChange(B,u,t)self:Update()end;self:Update()self:Capture(false,true)end;function av:GetContainer()return self._container end;function av:OnMouseScroll(ab)if self._scrollbar then self._scrollbar:UpdateFromDirection(ab)end end;function av:Update()local B,f=self:GetSize()local as,at=self._container:GetSize()local aw=math.max(0.0,self._scrollbar:GetValue()*(at-f))self:Clear()self._scrollbar:Redraw()self._container:Reposition(1,1-aw,as,at)end;local ax=Panel.subclass('tablayout')function ax:Init(b,c,d,e,f,g)Panel.Init(self,b,c,d,e,f,g)self._tab_container=ai(self,1,1,e,1):SetHorizontal(true)self._tabs={}self._active_tab=nil end;function ax:SetTabSpacing(al)self._tab_container:SetSpacing(al)self._tab_container:Update()return self end;function ax:GetTabSpacing()return self._tab_container:GetSpacing()end;function ax:Update()local e,f=self:GetSize()self._tab_container:Reposition(1,1,e,1)local ay=self._active_tab;if ay then ay:Reposition(1,2,e,f-1)end end;function ax:Add(az,aA)local e,f=self:GetSize()local aB={active=false,label=a(self._tab_container,1,1,#az,1):SetColors(colors.lightGray,colors.gray):SetText(az),panel=aA:SetVisible(false):Reposition(1,2,e,f-1,self)}function aB.label.OnClick()self:SetActive(aB)end;local ay=#self._tabs==0;table.insert(self._tabs,aB)self._tabs[aB]=true;if ay then self:SetActive(aB)end;return aB end;function ax:Remove(aB)local aC=type(aB)if aC=='number'then aB=self._tabs[aB]elseif aB==nil then aB=self._active_tab elseif aC~='table'then error(string.format('bad argument #1 (number or table expected, got %s)',aC),1)end;if not self._tabs[aB]then return false end;for ao,ap in ipairs(self._tabs)do if ap==aB then table.remove(self._tabs,ao)break end end;self._tabs[aB]=nil;if aB==self._active_tab then if#self._tabs==0 then self:Clear()else self:SetActive(self._tabs[1])end end;return aB end;function ax:GetActive()return self._active_tab end;function ax:SetActive(aB)local ay=self._active_tab;if ay then ay.label:SetColors(colors.lightGray,colors.gray):Redraw()ay.panel:SetVisible(false)ay.active=false;self._active_tab=nil end;if self._tabs[aB]then aB.label:SetColors(colors.white,colors.lightGray):Redraw()aB.panel:SetVisible(true)aB.active=true;self._active_tab=aB;return true end;return false end;function ax:OnReposition(c,d,e,f,b)self:Update()end;local aD=Panel.subclass('progress')local aE={'f','f','7','7','8','8'}function aD:Init(b,c,d,e,f,g)Panel.Init(self,b,c,d,e,f,g)self._value=0;self._direction=false;self:Update()end;function aD:GetValue()return self._value end;function aD:SetValue(s)self._value=math.max(0.0,math.min(s,1.0))self:Update()return self end;function aD:IsHorizontal()return self._direction end;function aD:IsVertical()return not self._direction end;function aD:SetHorizontal()self._direction=true;self:Update()return self end;function aD:SetVertical()self._direction=false;self:Update()return self end;function aD:Update()local e,f=self:GetSize()if self._direction then local aF,aG=math.modf(self._value*e)local aH=aF+math.ceil(aG)local aI=table.concat({string.char(127):rep(aH),(' '):rep(e-aH)})local aJ=table.concat({('0'):rep(aF),aG>0 and aE[math.floor(5*aG+0.5)+1]or'',('f'):rep(e-aH)})local aK=('f'):rep(e)for d=1,f do self:BlitAt(1,d,aI,aJ,aK)end else local aL,aG=math.modf(self._value*f)local aM=(' '):rep(e)local aN,aO,aP=string.char(127):rep(e),('0'):rep(e),('f'):rep(e)for d=f,f-aL+1,-1 do self:BlitAt(1,d,aN,aO,aP)end;for d=f-aL-(aG>0.0 and 1 or 0),1,-1 do self:BlitAt(1,d,aM,aO,aP)end;if aG>0.0 then local m=aE[math.floor(5*aG+0.5)+1]self:BlitAt(1,f-aL,aN,m:rep(e),aP)end end end;function aD:OnReposition(c,d,e,f,b)self:Update()end;return{Input=C,Label=a,ListLayout=ai,NumWang=r,Process=W,Progress=aD,Scrollbar=ac,ScrollLayout=av,TabLayout=ax}end)()
local Cache = (function()local a={__name='cache'}a.__index=a;setmetatable(a,{__call=function(_,b,weak_mode)if weak_mode and weak_mode~='k'and weak_mode~='v'then error(("bad argument #2 ('k', 'v', or nil expected, got %s)"):format(weak_mode))end;local c=setmetatable({_store=nil,_store_expirations=nil,_ttl=b,_asyncCalculations={}},a)c:Clear()return c end})function a:GetTTL()return self._ttl end;function a:SetTTL(b)self._ttl=b end;function a:Clear(d)if d then self._store[d]=nil;self._store_expirations[d]=nil else self._store=weak_mode and setmetatable({},{__mode=weak_mode})or{}self._store_expirations=weak_mode and weak_mode=='k'and setmetatable({},{__mode='k'})or{}end end;function a:Set(d,e)if not d then return end;self._store[d]=e;if self._ttl then self._store_expirations[d]=os.clock()+self._ttl end end;function a:Get(d)if not d then error('key is nil')end;if self._ttl then local b=self._store_expirations[d]if b and b<os.clock()then self:Clear(d)end end;local e=self._store[d]if not e and self.Caclulate then local f,g=pcall(self.Caclulate,self,d)if not f then os.queueEvent('cache_calculate_error',g)return nil end;self:Set(d,g)return g end;return e end;if Promise then function a:GetAsync(d)if not d then return Promise.reject('key is nil')end;if self._asyncCalculations[d]then return self._asyncCalculations[d]end;if self._ttl then local b=self._store_expirations[d]if b and b<os.clock()then self:Clear(d)end end;local e=self._store[d]if not e and self.CaclulateAsync then local f,g=pcall(self.CaclulateAsync,self,d)if not f then os.queueEvent('cache_calculate_async_error',g)return Promise.reject(g)end;local h=g:Then(function(i)self._asyncCalculations[d]=nil;self:Set(d,i)return i end,function(j)self._asyncCalculations[d]=nil;os.queueEvent('cache_calculate_async_error',j)return Promise.reject(j)end)self._asyncCalculations[d]=h;return h end;return Promise.resolve(e)end end;function a:SetCalculateFunc(k)self.Calculate=k;return self end;function a:SetCalculateAsyncFunc(k)self.CaclulateAsync=k;return self end;return a;end)()

local OPTIONS, ARGUMENTS = parseArgs({ ... }, {
  opts = {},
  pos = {
    { nargs = 1, dest = 'url', required = false }
  }
})

--[[
    Base64 enc / dec
    By Alex Kloss <alexthkloss@web.de>
    LGPL2
    http://lua-users.org/wiki/BaseSixtyFour
]]--
do  local a='ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/'
    function enc(b)return(b:gsub('.',function(c)local d,a='',c:byte()for e=8,1,-1 do d=d..(a%2^e-a%2^(e-1)>0 and'1'or'0')end;return d end)..'0000'):gsub('%d%d%d?%d?%d?%d?',function(c)if#c<6 then return''end;local f=0;for e=1,6 do f=f+(c:sub(e,e)=='1'and 2^(6-e)or 0)end;return a:sub(f+1,f+1)end)..({'','==','='})[#b%3+1]end
    function dec(b)b=string.gsub(b,'[^'..a..'=]','')return b:gsub('.',function(c)if c=='='then return''end;local d,g='',a:find(c)-1;for e=6,1,-1 do d=d..(g%2^e-g%2^(e-1)>0 and'1'or'0')end;return d end):gsub('%d%d%d?%d?%d?%d?%d?%d?',function(c)if#c~=8 then return''end;local f=0;for e=1,8 do f=f+(c:sub(e,e)=='1'and 2^(8-e)or 0)end;return string.char(f)end)end
end

-- https://gist.github.com/jrus/3197011
do local a=math.random;function uuid()local b='xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'return string.gsub(b,'[xy]',function(c)local d=c=='x'and a(0,0xf)or a(8,0xb)return string.format('%x',d)end)end end

--[[
    Crc32
    By David Manura
    MIT
    http://lua-users.org/wiki/BaseSixtyFour
]]--
do local type=type;local require=require;local setmetatable=setmetatable;local a=require('bit32')local b=a.bxor;local c=a.bnot;local d=a.band;local e=a.rshift;local f=0xEDB88320;local function g(h)local i={}local j=setmetatable({},i)function i:__index(k)local l=h(k)j[k]=l;return l end;return j end;local m=g(function(n)local o=n;for p=1,8 do local q=d(o,1)o=e(o,1)if q==1 then o=b(o,f)end end;return o end)local function r(s,o)o=c(o or 0)local t=e(o,8)local u=m[b(o%256,s)]return c(b(t,u))end;local function v(w,o)o=o or 0;for n=1,#w do o=r(w:byte(n),o)end;return o end;function crc32(w,o)if type(w)=='string'then return v(w,o)else return r(w,o)end end end

-- Helper functions
function sortedpairs(tbl)
  local keys = {}
  for k, _ in pairs(tbl) do table.insert(keys, k) end
  table.sort(keys)

  local i, k
  return function()
    i, k = next(keys, i)
    return k, tbl[k]
  end
end

function nestedpairs(tbl)
  local stack = { { tbl = tbl, lastKey = nil } }
  return function()
    local ret = nil
    while ret == nil and #stack > 0 do
      local top = stack[#stack]
      local key, value = next(top.tbl, top.lastKey)
      top.lastKey = key

      if value then
        if type(value) == 'table' then
          table.insert(stack, { tbl = value, lastKey = nil })
        else
          ret = { key, value, #stack }
        end
      end

      if key == nil then
        table.remove(stack)
      end
    end
    return ret
  end
end

-- TODO: Turn into iterator
function tokenize(str, sep)
  sep = sep or '[^%s]+'
  local tokens, last_epos = {}, 0
  for spos, token, epos in str:gmatch('()('..sep..')()') do
    if #tokens == 0 and spos > 1 then
      table.insert(tokens, '')
    end
    table.insert(tokens, token)
    last_epos = epos
  end
  if last_epos <= #str then
    table.insert(tokens, '')
  end
  return tokens
end

-- Base setup
local EVENTLOOP = Eventloop()

Timers.setEventloop(EVENTLOOP)
Promise.setEventloop(EVENTLOOP)
Panel.setEventloop(EVENTLOOP)

-- Gui setup
local TERM = term.current()
local TERM_W, TERM_H = term.getSize()

local version = '2.0 RC'
local title = 'WebSocket Monitor v'..version
local headerPanel = Controls.Label(nil, 1, 1, TERM_W, 1):SetName('header')
  :SetColors(colors.black, colors.lightGray):SetAlignment(8):SetText(title)

local shellPanel = nil
if multishell then
  shellPanel = Controls.Label(headerPanel, TERM_W - 7, 1, 5, 1):SetName('shell')
    :SetColors(colors.white, colors.blue):SetAlignment(7):SetText('SHELL')
  function shellPanel:OnClick()
    shell.switchTab(shell.openTab('/rom/programs/shell.lua'))
  end
end

local exitPanel = Controls.Label(headerPanel, TERM_W, 1, 1, 1):SetName('exit')
  :SetColors(colors.white, colors.red):SetAlignment(7):SetText('X')
function exitPanel:OnClick() os.queueEvent('terminate') end

function headerPanel:OnReposition(x, y, w, h)
  if shellPanel then
    shellPanel:Reposition(w - 7, 1)
  end
  exitPanel:Reposition(w, 1)
end

local tipPanel = Controls.Label(nil, 1, 2, TERM_W, 1):SetName('tip')
  :SetColors(colors.gray, colors.black):SetAlignment(8):SetText('Welcome!')

local logPanel = Panel(nil, 1, 3, TERM_W, TERM_H - 3):SetName('log')

local inputPanel = Controls.Input(nil, 1, TERM_H, TERM_W, 1):SetName('input')
  :SetColors(colors.black, colors.lightGray):Clear():SetPrefix('> '):Focus()

local rootPanel = Panel.getByWindow(TERM)
function rootPanel:OnReposition(x, y, w, h)
  headerPanel:Reposition(1, 1, w, 1)
  tipPanel:Reposition(1, 2, w, 1)
  logPanel:Reposition(1, 3, w, h - 3)
  inputPanel:Reposition(1, h, w, 1)
end

-- Rotating tips
local TIP_INDEX = 0
local TIPS = {
  "Try the 'help' command",
  'Try up or down arrow!',
  'Subscribe & skip passwords',
  'WebSockets, and how!'
}
local function tipUpdate()
  TIP_INDEX = TIP_INDEX + 1
  if TIP_INDEX > #TIPS then TIP_INDEX = 1 end
  local tip = TIPS[TIP_INDEX]
  tipPanel:SetText(tip)
end
Timers.create(8, -1, tipUpdate)

-- Logging
local LOG_BG, LOG_LEVEL_COLORS = 'f', setmetatable(
  { debug = 'a', info = '3', usage = '4', warning = '1', error = 'e', ['>'] = '7' },
  { __index = function() return '8' end }
)
local log = setmetatable({}, {
  __call = function(self, level, format, ...)
    local w, h = logPanel:GetSize()

    level = level or ''
    local sep = level == '' and '' or (level == '>' and ' ' or ': ')
    local msg = level..sep..string.format(format, ...)
    
    local fg
    if level == '>' then
      fg = LOG_LEVEL_COLORS[level]:rep(#level)..'0'..('8'):rep(#msg - #level - 1)
    else
      fg = LOG_LEVEL_COLORS[level]:rep(#level)..('0'):rep(#msg - #level)
    end

    local msgWrapped = strings.wrap(msg, w)

    local written = 0
    for i = 1, #msgWrapped  do
      local msgPart = msgWrapped[i]
      local fgPart = fg:sub(written + 1, written + #msgPart)

      local _, y = logPanel:GetCursorPos()
      if y > h then
        logPanel:Scroll(1)
        logPanel:SetCursorPos(1, h)
      end
      logPanel:Blit(msgPart, fgPart, LOG_BG:rep(#msgPart))
      logPanel:SetCursorPos(1, y + 1)

      written = written + #msgPart
    end
  end,
  __index = function(self, key)
    local existing = rawget(self, key)
    if existing then return existing end
    local generated = function(...) log(key, ...) end
    rawset(self, key, generated)
    return generated
  end
})
for k, _ in pairs(LOG_LEVEL_COLORS) do log[k] = function(...) log(k, ...) end end

-- Core operation
local HISTORY = {}
local historyFile = fs.open('/.wsm-history-new', 'r')
if historyFile then
    while true do
        local line = historyFile.readLine()
        if not line then break end
        table.insert(HISTORY, line)
    end
    historyFile.close()
end

local CLIENT = nil
local CLIENT_URL = nil

local REQUESTS = {}
local CACHE = Cache()

local SUBSCRIPTIONS = {
--[[
    ['instance'] = {
        subscribed = boolean,
        syncAll = boolean,
        syncFiles = {
            ['path'] = boolean,
        },
    },
]]--
}

local LOCKS = {} -- ['path'] = { owner = string, promise = Promise }

local function canLock(path)
  local existing = LOCKS[path]
  if existing then
    return false, existing
  end
  return true
end

local function release(path)
  local existing = LOCKS[path]
  if existing then
    LOCKS[path] = nil

    local file = existing.file
    existing.file = nil
    file.close()

    existing.promise:Resolve()
  end
end

local function lock(path, mode, owner)
  path = path:lower()

  local canlock, existing = canLock(path)
  if not canlock then
    return existing.promise
      :Then(function()
        return lock(path, mode, owner)
      end)
  end

  if not string.find(mode, 'b') then mode = mode .. 'b' end
  local file, err = fs.open(path, mode)
  if err then
    return Promise.reject(err)
  end

  local lockdata = {
    owner = owner or 'unknown',
    path = path,
    file = file,
    promise = Promise(),
    release = function()
      EVENTLOOP:QueueTask(release, path)
    end,
  }
  LOCKS[path] = lockdata

  return Promise.resolve(lockdata)
end

local function relock(lockdata, mode)
  -- Expect lockdata to match and still be valid
  local canlock, existing = canLock(lockdata.path)
  if canlock or existing ~= lockdata then
    return Promise.reject('cannot relock released lock')
  end

  -- Close existing handle
  pcall(lockdata.file.close) -- TODO: Do we care about failures?
  lockdata.file = nil

  -- Reopen with new mode
  if not string.find(mode, 'b') then mode = mode .. 'b' end
  local file, err = fs.open(lockdata.path, mode)
  if err then
    return Promise.reject(err)
  end

  lockdata.file = file

  return Promise.resolve(lockdata)
end

--[[local function calculateCrc32(path)
  if not fs.exists(path) then return Promise.reject('file not found') end
  return lock(path, 'r', 'crc32')
    :Then(function(lockdata)
      local hash = crc32(lockdata.file.readAll())
      lockdata.release()
      return hash
    end)
end]]

-- Handlers
local function handleWebsocketClose(url)
  if url ~= CLIENT_URL then return end
  CLIENT = nil
  CLIENT_URL = nil
  for instance, subscription in pairs(SUBSCRIPTIONS) do
      subscription.subscribed = false
  end
  log.info('socket closed')
end
EVENTLOOP:AddHandler('websocket_closed', handleWebsocketClose)

EVENTLOOP:AddHandler('websocket_message', function(url, rawMessage)
  if url ~= CLIENT_URL then return end

  -- Deserialize
  local message, err = textutils.unserialiseJSON(rawMessage)
  if err or type(message.type) ~= 'string' or #message.type == 0 then
    log.error('invalid message')
    return
  end

  -- Process
  if message.type == 'ping' then
    CLIENT.send(textutils.serialiseJSON({
      type = 'pong'
    }))
  elseif message.type == 'subscribe' then
    log('info', 'subscribed to %s', message.instance)
    local subscription = SUBSCRIPTIONS[message.instance]
    if not subscription then
      SUBSCRIPTIONS[message.instance] = {
        subscribed = true,
        syncAll = false,
        syncFiles = {},
      }
    else
      subscription.subscribed = true
    end
  elseif message.type == 'unsubscribe' then
    log('info', 'unsubscribed from %s (deleted: %s)', message.instance, tostring(message.deleted))
    local subscription = SUBSCRIPTIONS[message.instance]
    if subscription then subscription.subscribed = false end
  elseif message.type == 'file_modified' then
    log('info', 'modified %s:%s (%s)', message.instance, message.path, message.operation)
    
    local subscription = SUBSCRIPTIONS[message.instance]
    if subscription and subscription.subscribed and (subscription.syncAll or subscription.syncFiles[message.path:lower()]) then
      syncCheck(message.instance, message.path, message.crc)
    end
  elseif message.type == 'directory_modified' then
    log('info', 'modified %s:%s (%s)', message.instance, message.path, message.operation)
  end

  -- Run request resolvers
  if message.requestId then
    local requestResolvers = REQUESTS[message.requestId]
    if message.type == 'error' then
      requestResolvers.reject(message)
    else
      requestResolvers.resolve(message)
    end
  end
end)

local function sendRequest(data, timeout)
  if not CLIENT then return Promise.reject('not connected') end
  return Promise(function(resolve, reject)
    local requestId = uuid()
    REQUESTS[requestId] = {
      resolve = resolve,
      reject= reject
    }
    data.requestId = requestId
    CLIENT.send(textutils.serialiseJSON(data))
  end):Timeout(timeout or 5)
end

-- Commands
local COMMANDS
COMMANDS = {
  help = {
    usage = '[command]',
    desc = 'Show list of commands or usage and description for a command.',
    func = function(name)
      if not name then
        log(nil, 'available commands:')
        for k, v in sortedpairs(COMMANDS) do
          log(nil, '  %s', k)
        end
        return
      else
        local command = COMMANDS[name]
        if not command then
          log.error("unknown command '%s'", tokens[1])
          return
        end
        log.usage('%s %s', name, command.usage or '')
        if command.desc then
          log(nil, '  %s', command.desc)
        end
      end
    end
  },
  connect = {
    usage = '<url>',
    desc = 'Connect to a monitor server.',
    func = function(url)
      expect(1, url, 'string')

      if not CLIENT and CLIENT_URL then return Promise.reject('already connecting') end
      if CLIENT then return Promise.reject('already connected') end

      local uniqueId = uuid()
      if url:find('?', 1, true) then
          url = url .. '&_='..uniqueId
      else
          url = url .. '?_='..uniqueId
      end
      CLIENT_URL = url

      http.websocketAsync(url, {
          ['ngrok-skip-browser-warning'] = '1',
      })

      return Promise(function(resolve, reject)
        local function once(eventName, url, clientOrErr)
          if eventName == 'websocket_success' and url == CLIENT_URL then
            EVENTLOOP:RemoveProcessor(once)
            CLIENT = clientOrErr
            log.info('connected')
            resolve(clientOrErr)
          elseif eventName == 'websocket_failure' and url == CLIENT_URL then
            EVENTLOOP:RemoveProcessor(once)
            CLIENT = nil
            CLIENT_URL = nil
            if clientOrErr then
              log.error('failed to connect: ', clientOrErr)
            else
              log.error('failed to connect')
            end
            reject(clientOrErr)
          end
        end
        EVENTLOOP:AddProcessor(once)
      end):Then(function()
        return sendRequest({
          type = 'manifest',
          operation = 'list'
        }):Then(function(message)
          CACHE:Set('manifest:list', message.data)

          log(nil, 'available instances:')
          local fmtw = math.floor((TERM_W - 3) / 3)
          local fmt = string.format('  %%-%ds %%-%ds', fmtw, fmtw)
          for i = 1, #message.data, 2 do
            log(nil, string.format(fmt, message.data[i], message.data[i + 1] or ''))
          end

          local promises = {}
          for _, v in ipairs(message.data) do
            local promise = sendRequest({
              type = 'manifest',
              operation = 'contents',
              instance = v
            }):Then(function(message)
              local flattened = {}
              for v in nestedpairs(message.data) do
                local filename, filepath, depth = table.unpack(v)
                table.insert(flattened, filepath)
              end
              CACHE:Set('manifest:contents:'..message.instance, flattened)
            end)
            table.insert(promises, promise)
          end
          return Promise.all(promises)
        end)
      end)
    end },
  disconnect = {
    usage = nil,
    desc = 'Close current connection.',
    func = function()
      if not CLIENT then return Promise.reject('not connected') end
      CLIENT.close()
      handleWebsocketClose(CLIENT_URL)
      return Promise.resolve()
    end },
  list = {
    usage = nil,
    desc = 'List available instances.',
    func = function()
      if not CLIENT then return Promise.reject('not connected') end
      return sendRequest({
        type = 'manifest',
        operation = 'list'
      }):Then(function(message)
        log(nil, 'available instances:')
        local fmtw = math.floor((TERM_W - 3) / 3)
        local fmt = string.format('  %%-%ds %%-%ds', fmtw, fmtw)
        for i = 1, #message.data, 2 do
          log(nil, string.format(fmt, message.data[i], message.data[i + 1] or ''))
        end
        CACHE:Set('manifest:list', message.data)
        return message.data
      end, function(err)
        log.error('list request error: %s', err)
      end)
    end },
  contents = {
    usage = '<instance> [password]',
    desc = 'View contents of an instance.',
    func = function(instance, password)
      expect(1, instance, 'string')
      if not CLIENT then return Promise.reject('not connected') end
      return sendRequest({
        type = 'manifest',
        operation = 'contents',
        instance = instance,
        password = password
      }):Then(function(message)
        log(nil, 'contents of %s:', instance)
        local flattened = {}
        for v in nestedpairs(message.data) do
          local filename, filepath, depth = unpack(v)
          table.insert(flattened, filepath)
          log(nil, ('  '):rep(depth)..filename)
        end
        CACHE:Set('manifest:contents:'..instance, flattened)
        return message.data
      end, function(err)
        log.error('contents request error: %s', err)
      end)
    end },
  info = {
    usage = '<instance> <path> [password]',
    desc = 'View info of a file.',
    func = function(instance, path, password)
      expect(1, instance, 'string')
      expect(2, path, 'string')
      if not CLIENT then return Promise.reject('not connected') end
      local requestType = (path:sub(-1) == '/' or path:sub(-1) == '\\') and 'directory' or 'file'
      return sendRequest({
        type = requestType,
        operation = 'info',
        instance = instance,
        password = password,
        path = path
      }):Then(function(message)
        log(nil, '%s info for %s:%s:', requestType, instance, path)
        for k, v in sortedpairs(message.data) do
          log(nil, '  %s = %s', k, tostring(v))
        end
        return message.data
      end, function(err)
        log.error('%s info request error: %s', requestType, err)
      end)
    end },
  subscribe = {
    usage = '<instance> [password]',
    desc = 'Subscribe to events for an instance.',
    func = function(instance, password)
      expect(1, instance, 'string')
      if not CLIENT then return Promise.reject('not connected') end
      return sendRequest({
        type = 'subscribe',
        instance = instance,
        password = password,
      })
    end },
  unsubscribe = {
    usage = '<instance>',
    desc = 'Unsubscribe from events for an instance.',
    func = function(instance)
      expect(1, instance, 'string')
      if not CLIENT then return Promise.reject('not connected') end
      return sendRequest({
        type = 'unsubscribe',
        instance = instance,
      })
    end },
  fetch = {
    usage = '<instance> <path> [password]',
    desc = 'Fetch a file from an instance.',
    func = function(instance, path, password)
      expect(1, instance, 'string')
      expect(2, path, 'string')

      if not CLIENT then return Promise.reject('not connected') end

      return lock(path, 'w', 'fetch')
        :Then(function(lockdata)
          local file = lockdata.file

          log(nil, 'fetching...')

          sendRequest({
            type = 'file',
            operation = 'info',
            instance = instance,
            password = password,
            path = path
          }):Then(function(info)
            local totalLength = info.data.length

            -- Seek to end
            local offset, err = file.seek('set', totalLength)
            if err then
              return Promise.reject(err)
            else
              file.flush()
            end

            -- Request chunks
            local chunkPromises = {}

            for offset = 0, totalLength - 1, 4096 do
              local chunkLength = math.min(totalLength - offset, 4096)

              local promise = sendRequest({
                type = 'file',
                operation = 'fetch',
                instance = instance,
                password = password,
                path = path,
                data = {
                  encoding = 'base64',
                  offset = offset,
                  chunkLength = chunkLength,
                },
              }, 3):Then(function(message)
                -- Decode
                local data = dec(message.data.chunk)
                if #data ~= message.data.chunkLength then
                  return Promise.reject('chunk actual length differs from specified chunk length!')
                end
                
                -- Seek
                local offset, err = file.seek('set', message.data.offset)
                if err then return Promise.reject(err) end
                
                -- Write
                local success, err = pcall(file.write, data)
                if not success then return Promise.reject(err) end
              end)

              table.insert(chunkPromises, promise)
            end

            return Promise.all(chunkPromises)
              :Finally(lockdata.release)
          end):Then(function()
            log(nil, '  complete!')
          end, function(err)
            log('error', err)
          end)

        end)
    end },
  sync = {
    usage = '<instance> <path> [password]',
    desc = 'Sync a file from an instance.',
    func = function(instance, path, password)
      expect(1, instance, 'string')
      expect(2, path, 'string')

      if not CLIENT then return Promise.reject('not connected') end

      -- Subscribe if not already
      local subscription = SUBSCRIPTIONS[instance]
      local subPromise

      if not subscription or not subscription.subscribed then
        subPromise = sendRequest({
          type = 'subscribe',
          instance = instance,
          password = password,
        })
      else
        subPromise = Promise.resolve()
      end

      -- Get info
      return subPromise:Then(function()
        return sendRequest({
          type = 'file',
          operation = 'info',
          instance = instance,
          password = password,
          path = path
        }):Then(function(info)
          -- Instance and file exist
          local subscription = SUBSCRIPTIONS[instance]
          subscription.syncFiles[path] = true

          -- Check if a fetch is needed
          return lock(path, 'r', 'sync-check')
            :Then(function(lockdata)
              local filedata = lockdata.file.readAll()
              lockdata.release()

              local hash = crc32(filedata)
              if info.crc ~= hash then
                return COMMANDS.fetch.func(instance, path, password)
              end
            end, function()
              -- No file
              return COMMANDS.fetch.func(instance, path, password)
            end)
        end, function(err)
          -- No file?
          log('error', err)
        end)
      end, function(err)
        -- No instance?
        log('error', err)
      end)
    end },
  shell = { func = function() shell.switchTab(shell.openTab('/rom/programs/shell.lua')) end },
  exit = { func = function() os.queueEvent('terminate') end }
}

local COMMAND_NAMES = {}
for k, v in pairs(COMMANDS) do
  v.name = k
  table.insert(COMMAND_NAMES, k)
end
table.sort(COMMAND_NAMES)

-- TODO: This needs to be more efficient
local function COMMAND_COMPLETION(partial)
  if #partial == 0 then return end

  local tokens = tokenize(partial)
  if #tokens == 1 and tokens[1] == '' then
    return
  elseif #tokens == 2 then
    local command = COMMANDS[tokens[1]]
    if command and command.usage then
      local instances = CACHE:Get('manifest:list')
      if instances and #instances > 0 and command.usage:sub(1, 10) == '<instance>' then
        local completions = { command.name..' '..command.usage }
        for _, v in ipairs(instances) do
          table.insert(completions, command.name..' '..v)
        end
        return completion.choice(partial, completions, true)
      end
      return { command.usage }
    end
    return nil
  elseif #tokens == 3 then
    local command = COMMANDS[tokens[1]]
    if command and command.usage then
      local contents = CACHE:Get(string.format('manifest:contents:%s', tokens[2]))
      if contents and #contents > 0 and command.usage:sub(12, 17) == '<path>' then
        local completions = {}
        for _, path in ipairs(contents) do
          table.insert(completions, command.name..' '..tokens[2]..' '..path)
        end
        return completion.choice(partial, completions, true)
      end
      return nil
    end
    return nil
  end

  return completion.choice(partial, COMMAND_NAMES, true)
end

local function runCommand(name, ...)
  local command = COMMANDS[name]
  if not command then
    log.error("unknown command '%s'", name)
  else
    local success, result = xpcall(command.func, debug.traceback, ...)
    if not success then
      if rprint then rprint(result) end
      log(eventName, result:sub(1, result:find('\n')))
    else
      Promise.resolve(result)
        :Catch(function(err)
          if rprint then rprint(err) end
          log(eventName, err:sub(1, err:find('\n')))
        end)
    end
  end
end

local function processInput(text)
  local tokens = tokenize(text)
  if #tokens == 1 and tokens[1] == '' then return end

  -- Save in history
  if HISTORY[#HISTORY] ~= text then
    table.insert(HISTORY, text)
  end

  log('>', text)

  -- Call command
  runCommand(tokens[1], select(2, table.unpack(tokens)))
end

inputPanel:SetHistory(HISTORY):SetCompletionHandler(COMMAND_COMPLETION)
function inputPanel:OnBlur() self:Focus() end
function inputPanel:OnEnter(text)
  if not text or #text == 0 then return end
  processInput(text)
  self:SetValue('')
end

-- Error handler
EVENTLOOP:AddProcessor(function(eventName, err)
  if eventName:find('error') == nil then return end
  log(eventName, err:sub(1, err:find('\n')))
  if rprintf then rprintf('[%s] %s', eventName, err) end
end)

-- Run
if ARGUMENTS.url then
  runCommand('connect', ARGUMENTS.url)
end
EVENTLOOP:RunForever()

if CLIENT then CLIENT.close() end

-- Release all locks
for path, lockdata in pairs(LOCKS) do
  release(path)
end

-- Save history
local historyFile = fs.open('/.wsm-history-new', 'w')
if historyFile then
  for _, v in ipairs(HISTORY) do
    historyFile.writeLine(v)
  end
  historyFile.close()
end

log.debug('Goodbye!')
os.sleep(0.4)

TERM.clear()
TERM.setCursorPos(1, 1)
