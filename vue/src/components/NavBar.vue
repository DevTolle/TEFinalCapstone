<template>
  <div id="nav">
    <router-link class="nav-item" v-bind:to="{ name: 'home' }">
      <h2 id="header">QuizIt!</h2>
    </router-link>
    <router-link class="nav-item" v-bind:to="{ name: 'home' }">
      <i class="fa-solid fa-house"></i>
      Home
    </router-link>
    <router-link
      class="nav-item"
      v-bind:to="{ name: 'register' }"
      v-if="!$store.state.token"
    >
      <i class="fa-solid fa-cash-register"></i>
      Register
    </router-link>
    <router-link
      class="nav-item"
      v-bind:to="{ name: 'login' }"
      v-if="!$store.state.token"
    >
      <i class="fa-solid fa-right-from-bracket"></i>
      Login
    </router-link>
    <router-link
      class="nav-item"
      v-bind:to="{ name: 'logout' }"
      v-if="$store.state.token"
    >
      <i class="fa-solid fa-right-from-bracket"></i>
      Logout
    </router-link>
  </div>
</template>
<style>
#nav {
  background: white;
  padding: 2rem;
  padding-left: 4rem;
  text-align: center;
  border: black;
  border-style: solid;
  display: inline-flex;
  width: 100vw;
  justify-content: space-around;
}
#header {
  font-weight: bold;
  font-family: DynaPuff, sans-serif;
  text-align: left;
}
.nav-item {
  color: black;
  text-decoration: none;
  text-transform: none;
  margin-left: 20px;
  margin-right: 20px;
  font-weight: bold;
  font-size: 20px;
}
.nav-item:hover {
  text-decoration: none;
  text-transform: none;
}


.fa-solid fa-house-blank{
  background-color: yellow;
}
</style>