<template>
  <div id="nav">
    <router-link class="nav-item" v-bind:to="{ name: 'home' }">
      <i class="fa-solid fa-house"></i>
      <!-- This is a font awesome icon -->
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

<script>
export default {};
</script>

<style>


#nav{
  background: #48483A;
  padding: 2rem;
  padding-left: 4rem;


}

.nav-item {
  background: white;
  color: black;
  text-decoration: none;
  text-transform: none;
  padding: 10px;
  font-weight: bold;
  font-size: 20px;
}
</style>