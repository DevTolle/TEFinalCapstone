<!-- Main Application Template. 
     Note that you have classes from bootstrap available to you.
     See https://getbootstrap.com/docs/4.5/getting-started/introduction/ for reference on bootstrap -->
<template>
  <div id="app" class="container"> <!-- If you start to get random styling you don't like, remove container from this div -->  
    <nav-bar />
    <router-view />
    <deck-list />
  </div>
</template>

<script>
import NavBar from './components/NavBar.vue';
import DeckList from './components/DeckList.vue';

export default {
  components : {
    NavBar,
    DeckList
  }
}
</script>

<!-- Application-Wide Styles go here. 
     Any valid CSS or SCSS is allowable here. See https://sass-lang.com/documentation/style-rules for info on SCSS -->
<style lang="scss">

@import './styles/colors.scss';

// Import the bootstrap styles. If you want to override Bootstrap colors, it needs to happen above this line
@import '../node_modules/bootstrap/scss/bootstrap';

// Your custom styles go below this point

</style>